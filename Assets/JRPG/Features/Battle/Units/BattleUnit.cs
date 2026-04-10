using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BattleUnit : BoardEntity
    {
        [SerializeField] private UnitMover unitMover;

        [Inject] private BoardInput _input;

        private void Awake()
        {
            _input.CellSelected += OnCellSelected;
        }

        private void OnDestroy()
        {
            _input.CellSelected -= OnCellSelected;
        }

        private void OnCellSelected(BoardCellSelection selection)
        {
            unitMover.MoveTo(selection);
        }

        public override void SetupCell(BoardCell cell)
        {
            cell.IsWalkable = false;
        }
    }
}