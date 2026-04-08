using UnityEngine;
using Zenject;

namespace JRPG.Features.Battle.Board
{
    public class BoardBootstrapper : MonoBehaviour
    {
        [Header("Component References")]
        [SerializeField] private Transform boardEntities;

        [Inject] private BoardMap _boardMap;
        [Inject] private BoardCoordinateMapper _boardCoordinateMapper;

        private void Awake()
        {
            BoardEntity[] entities = boardEntities.GetComponentsInChildren<BoardEntity>();

            foreach (BoardEntity boardEntity in entities)
            {
                Vector2Int boardPosition = _boardCoordinateMapper.WorldToBoard(boardEntity.transform.position);
                BoardCell cell = _boardMap.GetCell(boardPosition);
            }
        }
    }
}