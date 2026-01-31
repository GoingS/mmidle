using UnityEngine;

public class CombatArenaController : MonoBehaviour
{
    private SceneReferences _sceneReferences;
    private GameObject _currentPlayerInstance;
    private GameObject _currentEnemyInstance;
    private EnemyVisual _currentEnemyVisual;

    private CombatSubsystem _combatSubsystem;
    private Encounter _currentEncounter;

    private void Start()
    {
        _sceneReferences = ServiceContainer.Instance.Resolve<SceneReferences>();
        _combatSubsystem = ServiceContainer.Instance.Resolve<CombatSubsystem>();

        if (_combatSubsystem != null)
        {
            _combatSubsystem.OnEncounterStarted += HandleEncounterStarted;
            _combatSubsystem.OnEncounterEnded += HandleEncounterEnded;
            _combatSubsystem.OnPlayerAttack += HandlePlayerAttack;
        }

        SpawnPlayer();
    }

    private void OnDestroy()
    {
        if (_combatSubsystem != null)
        {
            _combatSubsystem.OnEncounterStarted -= HandleEncounterStarted;
            _combatSubsystem.OnEncounterEnded -= HandleEncounterEnded;
            _combatSubsystem.OnPlayerAttack -= HandlePlayerAttack;
        }

        UnsubscribeFromEncounter();
    }

    private void SpawnPlayer()
    {
        if (_sceneReferences == null || _sceneReferences.PlayerPrefab == null)
        {
            Debug.LogWarning("[CombatArenaController] No player prefab assigned.");
            return;
        }

        if (_currentPlayerInstance != null)
        {
            return;
        }

        _currentPlayerInstance = Instantiate(_sceneReferences.PlayerPrefab);
        _currentPlayerInstance.name = "Player";

        Transform spawnPoint = _sceneReferences.PlayerSpawnPoint;
        if (spawnPoint != null)
        {
            _currentPlayerInstance.transform.SetParent(spawnPoint);
            _currentPlayerInstance.transform.localPosition = Vector3.zero;
        }

        Debug.Log("[CombatArenaController] Player spawned.");
    }

    private void HandleEncounterStarted(Encounter encounter)
    {
        UnsubscribeFromEncounter();

        _currentEncounter = encounter;

        if (_currentEncounter != null)
        {
            _currentEncounter.OnEnemySpawned += HandleEnemySpawned;
            _currentEncounter.OnEnemyDefeated += HandleEnemyDefeated;
        }
    }

    private void HandleEncounterEnded(Encounter encounter)
    {
        UnsubscribeFromEncounter();
        DespawnEnemy();
    }

    private void UnsubscribeFromEncounter()
    {
        if (_currentEncounter != null)
        {
            _currentEncounter.OnEnemySpawned -= HandleEnemySpawned;
            _currentEncounter.OnEnemyDefeated -= HandleEnemyDefeated;
            _currentEncounter = null;
        }
    }

    private void HandleEnemySpawned(EnemyInstance enemyInstance)
    {
        SpawnEnemy(enemyInstance);
    }

    private void HandleEnemyDefeated(EnemyInstance enemyInstance)
    {
        DespawnEnemy();
    }

    private void SpawnEnemy(EnemyInstance enemyInstance)
    {
        if (_sceneReferences == null || _sceneReferences.EnemyPrefab == null)
        {
            Debug.LogWarning("[CombatArenaController] No enemy prefab assigned.");
            return;
        }

        DespawnEnemy();

        _currentEnemyInstance = Instantiate(_sceneReferences.EnemyPrefab);
        _currentEnemyInstance.name = $"Enemy_{enemyInstance.Data.enemyName}";

        Transform spawnPoint = _sceneReferences.EnemySpawnPoint;
        if (spawnPoint != null)
        {
            _currentEnemyInstance.transform.SetParent(spawnPoint);
            _currentEnemyInstance.transform.localPosition = Vector3.zero;
        }

        _currentEnemyVisual = _currentEnemyInstance.GetComponent<EnemyVisual>();
        if (_currentEnemyVisual != null)
        {
            _currentEnemyVisual.Setup(enemyInstance);
        }

        Debug.Log($"[CombatArenaController] Enemy spawned: {enemyInstance.Data.enemyName}");
    }

    private void DespawnEnemy()
    {
        if (_currentEnemyInstance != null)
        {
            Destroy(_currentEnemyInstance);
            _currentEnemyInstance = null;
            _currentEnemyVisual = null;
        }
    }

    private void HandlePlayerAttack(float damage)
    {
        if (_currentEnemyVisual != null)
        {
            _currentEnemyVisual.OnDamageTaken();
        }
    }
}
