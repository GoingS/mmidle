using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private SceneReferences _sceneReferences;

    private GameManager _gameManager;

    private void Start()
    {
        InitializeServices();
    }

    private void InitializeServices()
    {
        ServiceContainer container = ServiceContainer.Instance;

        // Load regions from Resources
        RegionData[] allRegions = ScriptableObjectUtils.GetAll<RegionData>();
        RegionData startingRegion = ScriptableObjectUtils.Get<RegionData>();

        // Load dungeon floors from Resources
        DungeonFloorData[] allDungeonFloors = ScriptableObjectUtils.GetAll<DungeonFloorData>();

        // 1. Register SceneReferences
        container.RegisterInstance(_sceneReferences);

        // 2. Create & register RegionProgressionSubsystem
        RegionProgressionSubsystem regionProgression = new RegionProgressionSubsystem();
        regionProgression.Initialize(allRegions, startingRegion);
        container.RegisterInstance(regionProgression);

        // 3. Create & register Player
        Player player = new Player();
        StartingInfoData startingInfo = ScriptableObjectUtils.Get<StartingInfoData>();
        player.Initialize(startingInfo, regionProgression);
        container.RegisterInstance(player);

        // 4. Create & register DungeonSubsystem
        DungeonSubsystem dungeonSubsystem = new DungeonSubsystem();
        dungeonSubsystem.Initialize(allDungeonFloors, player, regionProgression);
        container.RegisterInstance(dungeonSubsystem);

        // 5. Create & register DropSubsystem
        DropSubsystem dropSubsystem = new DropSubsystem();
        dropSubsystem.Initialize();
        container.RegisterInstance(dropSubsystem);

        // 6. Create & register CombatSubsystem
        CombatSubsystem combatSubsystem = new CombatSubsystem();
        combatSubsystem.Initialize(player, dropSubsystem, dungeonSubsystem);
        container.RegisterInstance(combatSubsystem);

        // 6b. Create & register RefinementSubsystem
        RefinementSubsystem refinementSubsystem = new RefinementSubsystem();
        refinementSubsystem.Initialize(player);
        container.RegisterInstance(refinementSubsystem);

        // 7. Create & register GameManager
        _gameManager = _sceneReferences.GameManager;
        _gameManager.Initialize(regionProgression, combatSubsystem, dungeonSubsystem, _sceneReferences, player);
        container.RegisterInstance(_gameManager);

        // 8. Initialize CombatArenaController
        _sceneReferences.CombatArenaController.Initialize(_sceneReferences, combatSubsystem);

        // 9. Initialize UI
        _sceneReferences.UIRegionViewer.Initialize();
        container.RegisterInstance(_sceneReferences.UIRegionViewer);

        _sceneReferences.UIRefinementPanel.Initialize(refinementSubsystem, player);
        container.RegisterInstance(_sceneReferences.UIRefinementPanel);

        _sceneReferences.UIManager.Initialize(_sceneReferences.UIRefinementPanel, _sceneReferences.UIInventoryView, dungeonSubsystem);
        container.RegisterInstance(_sceneReferences.UIManager);

        _sceneReferences.UIInventoryView.Initialize(player);
        container.RegisterInstance(_sceneReferences.UIInventoryView);

        _sceneReferences.UIPlayerStats.Initialize(player, regionProgression, dungeonSubsystem);
        container.RegisterInstance(_sceneReferences.UIPlayerStats);

        // 10. Initialize subsystems
        if (startingRegion != null && regionProgression.CurrentRegion == null)
        {
            regionProgression.LoadRegion(startingRegion);
        }
        else if (regionProgression.CurrentRegion != null)
        {
            // Trigger initial region load for saved region
            regionProgression.LoadRegion(regionProgression.CurrentRegion);
        }

    }

    private void OnDestroy()
    {
        _sceneReferences.CombatArenaController?.Shutdown();
        _gameManager?.Shutdown();
        ServiceContainer.ResetInstance();
    }
}
