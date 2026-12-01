using System.Collections.Generic; 
using Godot;

namespace DoomSlinger;

public partial class AlgoSection : Panel, ISection
{
    [Export] private GameData gameData;
    [Export] private ButtonMatrix bidMatrix;
    [Export] private BidDataDisplay bidDataDisplay;
    [Export] private SectionRevealer revealer;

    public void Toggle() => revealer?.Toggle();
    public void SetOpen(bool open) => revealer?.SetOpen(open);
    public bool IsOpen => revealer?.IsOpen ?? false;

    private readonly Dictionary<MatrixCell, Bid> ActiveBids = [];
    private readonly Dictionary<MatrixCell, Human> CellOwners = [];
    private readonly Dictionary<Human, List<MatrixCell>> HumanSelections = [];

    private static readonly Color BidRevealColor = new(0.85f, 0.85f, 0.85f);

    private Human currentHuman;

    public override void _Ready()
    {
        for (int i = 0; i < bidMatrix.Count; i++)
        {
            MatrixCell cell = bidMatrix.GetCell(i);
            cell.Button.MouseEntered += () => HoverCell(cell);
            cell.Button.Pressed += () => ClickCell(cell);
        }
    }

    private readonly DeltaTimer BidGenTimer = new (8);
    private readonly DeltaTimer expiryFlashTimer = new (1);
    public override void _Process(double delta)
    {
        if(BidGenTimer.Delta(delta))
        {
            GenerateBatchOfBids();
        }
        UpdateBidExpiries(delta);
    }
    
    public void DisplayHuman(Human human)
    {
        currentHuman = human;
        UpdateAllCellDisplays();
    }

    private void GenerateBatchOfBids()
    {
        List<MatrixCell> freeCells = [];
        for (int i = 0; i < bidMatrix.Count; i++)
        {
            MatrixCell cell = bidMatrix.GetCell(i);
            if (cell != null && !ActiveBids.ContainsKey(cell)) freeCells.Add(cell);
        }

        if (freeCells.Count == 0) return;

        var cascade = CreateTween();
        int numberOfBids = Mathf.Min(GD.RandRange(1, 10), freeCells.Count);

        for (int i = 0; i < numberOfBids; i++)
        {
            int pick = GD.RandRange(i, freeCells.Count - 1);
            (freeCells[i], freeCells[pick]) = (freeCells[pick], freeCells[i]);

            MatrixCell cell = freeCells[i];
            Bid bid = new(gameData.GetRandomCompany(), gameData.ContentTypes);
            ActiveBids.Add(cell, bid);
            cell.Text.Text = $"${bid.BlockData.Price}";
            Color c = BidRevealColor;
            var capturedCell = cell;
            cascade.TweenInterval(0.07f);
            cascade.TweenCallback(Callable.From(() => capturedCell.Color = c));
        }
    }

    private void UpdateBidExpiries(double delta)
    {
        bool flashTick = expiryFlashTimer.Delta(delta);
        List<MatrixCell> expired = null;

        foreach (var (cell, bid) in ActiveBids)
        {
            if (CellOwners.ContainsKey(cell))
            {
                // Selected bids are safe: freeze their timer until deselected.
                bid.PauseExpiry();
                continue;
            }

            bid.ResumeExpiry();

            if (bid.TickExpiry(delta))
            {
                (expired ??= []).Add(cell);
            }
            else if (flashTick && bid.IsExpiring)
            {
                cell.PulseExpiry();
            }
        }

        if (expired == null) return;

        foreach (MatrixCell cell in expired)
        {
            ExpireBid(cell);
        }

        UpdateAllCellDisplays();
    }

    private void ExpireBid(MatrixCell cell)
    {
        ActiveBids.Remove(cell);

        if (CellOwners.TryGetValue(cell, out Human owner))
        {
            RemoveSelection(owner, cell);
            CellOwners.Remove(cell);
        }

        cell.Reset();
    }

    public Bid TryConsumeFirstBid(Human human)
    {
        if (!HumanSelections.TryGetValue(human, out var list) || list.Count == 0)
            return null;

        MatrixCell cell = list[0];
        if (!ActiveBids.TryGetValue(cell, out Bid bid))
        {
            RemoveSelection(human, cell);
            CellOwners.Remove(cell);
            return null;
        }

        RemoveSelection(human, cell);
        CellOwners.Remove(cell);
        ActiveBids.Remove(cell);
        cell.Reset();

        return bid;
    }

    // Shows company and bid data. registered in this constructor.
    private void HoverCell(MatrixCell cell)
    {
        if(!ActiveBids.TryGetValue(cell, out Bid value)) return;
        bidDataDisplay.UpdateDisplay(value);
    }

    private void AddSelection(Human human, MatrixCell cell)
    {
        if (!HumanSelections.TryGetValue(human, out var list))
            HumanSelections[human] = list = [];
        list.Add(cell);
        human.SetOverFlowCount(list.Count);
    }

    private void RemoveSelection(Human human, MatrixCell cell)
    {
        if (HumanSelections.TryGetValue(human, out var list))
        {
            list.Remove(cell);
            human.SetOverFlowCount(list.Count);
        }
    }

    private void ClickCell(MatrixCell cell)
    {
        if (currentHuman == null || !currentHuman.Selected) return;
        if (!ActiveBids.TryGetValue(cell, out Bid _)) return;

        if (CellOwners.TryGetValue(cell, out Human owner) && owner == currentHuman)
        {
            CellOwners.Remove(cell);
            RemoveSelection(currentHuman, cell);
        }
        else
        {
            if (owner != null)
                RemoveSelection(owner, cell);
            CellOwners[cell] = currentHuman;
            AddSelection(currentHuman, cell);
        }

        UpdateAllCellDisplays();
    }

    private void UpdateAllCellDisplays()
    {
        foreach (var (cell, _) in ActiveBids)
        {
            if (CellOwners.TryGetValue(cell, out Human owner))
            {
                int index = HumanSelections[owner].IndexOf(cell) + 1;
                cell.HideSelectionNumber(false);
                cell.SetSelectionNumber(index, owner.ColorPhone);

                if(index == 1)
                {
                    cell.Flash(true);
                }
                else
                {
                    cell.Flash(false);
                }
            }
            else
            {
                cell.HideSelectionNumber(true);
            }
        }
    }
}
