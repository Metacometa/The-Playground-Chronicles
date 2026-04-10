using System;
using UnityEngine;

namespace JRPG.Features.Battle.Board
{
    public abstract class BoardEntity : MonoBehaviour
    {
        public abstract void SetupCell(BoardCell cell);
    }
}