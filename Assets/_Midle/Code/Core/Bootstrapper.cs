using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private SceneReferences _sceneReferences;

    private GameManager _gameManager;

    private void Awake()
    {
        InitializeServices();
    }

    private void Update()
    {
        _gameManager?.Update(Time.deltaTime);
    }

    private void InitializeServices()
    {
        ServiceContainer container = ServiceContainer.Instance;

        // Load regions from Resources
        RegionData[] allRegions = ScriptableObjectUtils.AllRegions;
        RegionData startingRegion = ScriptableObjectUtils.GetFirstRegion();

        // 1. Register SceneReferences
        container.RegisterInstance(_sceneReferences);

        // 2. Create & register RegionProgressionSubsystem
        RegionProgressionSubsystem regionProgression = new RegionProgressionSubsystem();
        regionProgression.Initialize(allRegions, startingRegion);
        container.RegisterInstance(regionProgression);

        // 3. Register UIManager factory (bridge existing singleton)
        container.RegisterFactory(() => UIManager.Instance);

        // 4. Create & register Player
        Player player = new Player();
        player.Initialize();
        container.RegisterInstance(player);

        // 5. Create & register DropSubsystem
        DropSubsystem dropSubsystem = new DropSubsystem();
        dropSubsystem.Initialize();
        container.RegisterInstance(dropSubsystem);

        // 6. Create & register CombatSubsystem
        CombatSubsystem combatSubsystem = new CombatSubsystem();
        combatSubsystem.Initialize(player, dropSubsystem, regionProgression);
        container.RegisterInstance(combatSubsystem);

        // 7. Create & register GameManager
        _gameManager = new GameManager();
        _gameManager.Initialize(regionProgression, combatSubsystem, _sceneReferences);
        container.RegisterInstance(_gameManager);

        // 8. Initialize subsystems
        if (startingRegion != null && regionProgression.CurrentRegion == null)
        {
            regionProgression.LoadRegion(startingRegion);
        }
        else if (regionProgression.CurrentRegion != null)
        {
            // Trigger initial region load for saved region
            regionProgression.LoadRegion(regionProgression.CurrentRegion);
        }

        Debug.Log("[Bootstrapper] All services initialized");
    }

    private void OnDestroy()
    {
        _gameManager?.Shutdown();
        ServiceContainer.ResetInstance();
    }
}
