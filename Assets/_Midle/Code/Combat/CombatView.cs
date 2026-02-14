using UnityEngine;

public class CombatView : MonoBehaviour
{
    private SceneReferences _sceneReferences;
    private GameObject _currentPlayerInstance;
    private GameObject _currentEnemyInstance;
    private EnemyVisual _currentEnemyVisual;

    private CombatSubsystem _combatSubsystem;
    private Encounter _currentEncounter;

    public void Initialize(SceneReferences sceneReferences, CombatSubsystem combatSubsystem)
    {
        _sceneReferences = sceneReferences;
        _combatSubsystem = combatSubsystem;

        if (_combatSubsystem != null)
        {
            _combatSubsystem.OnEncounterStarted += HandleEncounterStarted;
            _combatSubsystem.OnEncounterEnded += HandleEncounterEnded;
            _combatSubsystem.OnPlayerAttack += HandlePlayerAttack;
            _combatSubsystem.OnPlayerDamaged += HandlePlayerDamaged;
        }

        SpawnPlayer();
    }

    public void Shutdown()
    {
        if (_combatSubsystem != null)
        {
            _combatSubsystem.OnEncounterStarted -= HandleEncounterStarted;
            _combatSubsystem.OnEncounterEnded -= HandleEncounterEnded;
            _combatSubsystem.OnPlayerAttack -= HandlePlayerAttack;
            _combatSubsystem.OnPlayerDamaged -= HandlePlayerDamaged;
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
            _currentPlayerInstance.transform.localRotation = Quaternion.identity;
            _currentPlayerInstance.transform.localScale = Vector3.one;
        }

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
        // Don't despawn here - SpawnEnemy already handles cleanup
        // and this would destroy the newly spawned enemy visual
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
            _currentEnemyInstance.transform.localRotation = Quaternion.identity;
            _currentEnemyInstance.transform.localScale = Vector3.one;
        }

        _currentEnemyVisual = _currentEnemyInstance.GetComponent<EnemyVisual>();
        if (_currentEnemyVisual != null)
        {
            _currentEnemyVisual.Setup(enemyInstance);
        }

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
            // Show damage text on enemy (Player dealt damage)
            ShowFloatingText(damage, _currentEnemyInstance.transform.position, _sceneReferences.EnemyDamageColor);
        }
    }

    private void HandlePlayerDamaged(float damage)
    {
        if (_currentPlayerInstance != null)
        {
            // Show damage text on player (Player took damage)
            ShowFloatingText(damage, _currentPlayerInstance.transform.position, _sceneReferences.PlayerDamageColor);
        }
    }

    private void ShowFloatingText(float damage, Vector3 position, Color color)
    {
        if (_sceneReferences.FloatingTextPrefab == null) return;

        // Offset slightly above the character
        Vector3 spawnPosition = position + Vector3.up * 0.25f;
        // Add random horizontal offset for variety
        spawnPosition.x += Random.Range(-0.5f, 0.5f);

        FloatingText textInstance = Instantiate(_sceneReferences.FloatingTextPrefab, spawnPosition, Quaternion.identity);
        textInstance.Init(damage, null, color);
    }
}
