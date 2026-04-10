using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class Obstacle : BoardEntity
    {
        public override void SetupCell(BoardCell cell)
        {
            cell.IsWalkable = false;
        }
    }
}