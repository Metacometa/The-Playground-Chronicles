using UnityEngine;

namespace JRPG.Features.Battle.Board
{
    public class BoardCell : MonoBehaviour
    {
        public bool IsWalkable { get; set; }
        public bool IsOccupied => Occupant != null;

        public BoardEntity Occupant;

        public BoardCell()
        {
            IsWalkable = true;
            Occupant = null;
        }

        public void SetOccupant(BoardEntity occupant)
        {
            Occupant = occupant;
            Occupant.SetupCell(this);
        }
    }
}