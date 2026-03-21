using UnityEngine;

namespace Runner
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private float gameSpeed = 1f;
        
        [Header("Main refs")]
        [SerializeField] private GameObject playerPrefab;
        
        public float GameSpeed => gameSpeed;
    }
}
