using UnityEngine;
using UnityEngine.UI;

public class SceneReferences : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private GameObject _enemyPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform _enemySpawnPoint;
    [SerializeField] private Transform _playerSpawnPoint;

    [Header("Region")]
    [SerializeField] private Image _regionBackground;

    public GameObject PlayerPrefab => _playerPrefab;
    public GameObject EnemyPrefab => _enemyPrefab;
    public Transform EnemySpawnPoint => _enemySpawnPoint;
    public Transform PlayerSpawnPoint => _playerSpawnPoint;
    public Image RegionBackground => _regionBackground;
}
