using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace TilePaint
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Transform floorTiles;
        [Header("Input")]
        [SerializeField] private InputActionReference playerAction;
        [Header("Events")]
        [Space(5)]
        [SerializeField] private UnityEvent onGameOver;
        [Space(5)]
        [SerializeField] private UnityEvent onGameWon;

        public bool GameOver { get; private set; } = false;
        public bool GameWon { get; private set; } = false;
        
        private int _tilesSwapped = 0;
        
        private void OnEnable()
        {
            foreach (Transform tile in floorTiles)
            {
                if (!tile.TryGetComponent<TileFloorPaint>(out var tileFloorPaint)) continue;
                tileFloorPaint.gameOverEvent.AddListener(OnGameOver);
                tileFloorPaint.tileSwappedEvent.AddListener(FloorTilesCheck);
            }
        }
        
        private void OnDisable()
        {
            foreach (Transform tile in floorTiles)
            {
                if (!tile.TryGetComponent<TileFloorPaint>(out var tileFloorPaint)) continue;
                tileFloorPaint.gameOverEvent.RemoveListener(OnGameOver);
                tileFloorPaint.tileSwappedEvent.RemoveListener(FloorTilesCheck);
            }
        }

        private void FloorTilesCheck()
        {
            _tilesSwapped += 1;
            
            if (_tilesSwapped >= floorTiles.childCount)
                OnGameWon();
        }

        private void OnGameOver()
        {
            if (GameWon) return;
            playerAction.action.Disable();
            GameOver = true;
            onGameOver?.Invoke();
        }

        private void OnGameWon()
        {
            if (GameOver) return;
            playerAction.action.Disable();
            GameWon = true;
            onGameWon?.Invoke();
        }
    }
}
