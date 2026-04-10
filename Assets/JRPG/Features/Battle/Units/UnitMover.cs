using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class UnitMover : MonoBehaviour
    {
        [SerializeField] private float speed = 0.2f;

        [Inject] private BoardPathfinder _pathfinder;
        [Inject] private BoardCoordinateMapper _mapper;
        [Inject] private BoardMap _map;

        private Coroutine _moveCoroutine;
        private Queue<Vector3> _path = new(); 

        public void MoveTo(BoardCellSelection selection)
        {
            SetPath(selection);
            
            if (_moveCoroutine == null)
                _moveCoroutine = StartCoroutine(MoveCoroutine());
        }

        private void SetPath(BoardCellSelection selection)
        {
            if (_path.Count > 0)
            {
                Vector3 currentTarget = _path.Peek();
                _path.Clear();
                _path.Enqueue(currentTarget);
            }

            Vector2Int boardCurrent = _mapper.WorldToBoard(transform.position);
            List<Vector2Int> boardPath = _pathfinder.GetBoardPath(_map, boardCurrent, selection.BoardPosition);
            if (boardPath == null)
            {
                Debug.Log("Путь не найден");
                return;
            }

            foreach (Vector2Int boardPoint in boardPath)
            {
                Vector3 tilePoint = _mapper.BoardToCellCenterWorld(boardPoint);
                _path.Enqueue(tilePoint);
            }
        }

        private IEnumerator MoveCoroutine()
        {
            while (_path.Count > 0)
            {
                Vector3 target = _path.Peek();

                if (HasReached(transform.position, target))
                {
                    transform.position = target;
                    _path.Dequeue();
                }
                else
                {
                    Move(target);
                }

                yield return null;
            }

            _moveCoroutine = null;
        }

        private void Move(Vector2 target)
        {
            Vector2 dir = (target - (Vector2)transform.position).normalized; 
            transform.position += (Vector3)dir * speed * Time.deltaTime;
        }

        private bool HasReached(Vector2 source, Vector2 target)
        {
            return Vector2.Distance(source, target) <= 0.01f;
        }
    }
}