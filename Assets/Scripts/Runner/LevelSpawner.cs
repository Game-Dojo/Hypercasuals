using System;
using UnityEngine;

namespace Runner
{
    public class LevelSpawner : MonoBehaviour
    {
        [SerializeField] private Transform levelContainer;
        
        [Header("Prefabs")]
        [SerializeField] private GameObject[] randomParts;

        private GameManager _gameManager;

        private void Awake()
        {
            _gameManager = GetComponent<GameManager>();
        }

        private void Update()
        {
            foreach (Transform road in levelContainer)
            {
                road.localPosition -= Vector3.forward * (_gameManager.GameSpeed * Time.deltaTime);

                if (road.localPosition.z < -50)
                {
                    road.localPosition = new Vector3(0, 0, 100f);
                }
            }
        }
    }
}
