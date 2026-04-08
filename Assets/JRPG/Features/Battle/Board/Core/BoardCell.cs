using UnityEngine;

namespace JRPG.Features.Battle.Board
{
    public class BoardCell : MonoBehaviour
    {
        public bool IsOccupied => Occupant != null;
        public BoardEntity Occupant;
    }
}