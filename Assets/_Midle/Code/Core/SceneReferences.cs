using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SceneReferences : MonoBehaviour
{
    [Header("Controllers")]
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private CombatView _combatArenaController;

    [Header("Prefabs")]
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private FloatingText _floatingTextPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform _enemySpawnPoint;
    [SerializeField] private Transform _playerSpawnPoint;

    [Header("Region")]
    [SerializeField] private Image _regionBackground;

    [Header("UI")]
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private UIRegionViewer _uiRegionViewer;
    [SerializeField] private UIRefinementPanel _uiRefinementPanel;
    [SerializeField] private UIInventoryView _uiInventoryView;
    [SerializeField] private UIPlayerStats _uiPlayerStats;

    [Header("Dungeon Info")]
    [SerializeField] private TMP_Text _dungeonFloorText;
    [SerializeField] private TMP_Text _dungeonBattleText;

    [Header("Colors")]
    [SerializeField] private Color _playerDamageColor = Color.red;
    [SerializeField] private Color _enemyDamageColor = Color.yellow;

    public GameManager GameManager => _gameManager;
    public CombatView CombatArenaController => _combatArenaController;
    public GameObject PlayerPrefab => _playerPrefab;
    public GameObject EnemyPrefab => _enemyPrefab;
    public Transform EnemySpawnPoint => _enemySpawnPoint;
    public Transform PlayerSpawnPoint => _playerSpawnPoint;
    public Image RegionBackground => _regionBackground;
    public UIManager UIManager => _uiManager;
    public UIRegionViewer UIRegionViewer => _uiRegionViewer;
    public UIRefinementPanel UIRefinementPanel => _uiRefinementPanel;
    public UIInventoryView UIInventoryView => _uiInventoryView;
    public UIPlayerStats UIPlayerStats => _uiPlayerStats;
    public TMP_Text DungeonFloorText => _dungeonFloorText;
    public TMP_Text DungeonBattleText => _dungeonBattleText;
    public FloatingText FloatingTextPrefab => _floatingTextPrefab;
    public Color PlayerDamageColor => _playerDamageColor;
    public Color EnemyDamageColor => _enemyDamageColor;
}
