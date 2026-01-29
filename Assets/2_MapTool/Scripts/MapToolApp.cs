using MapTool.Core;
using MapTool.Data;
using MapTool.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.IO;
using Falcon.Helpers.Singleton;

namespace MapTool
{
    /// <summary>
    /// Entry point for the Map Tool application.
    /// This script should be placed on a GameObject in the MapTool scene.
    /// </summary>
    public class MapToolApp : Singleton<MapToolApp>
    {
        [Header("Views")] [SerializeField] private NewMapView      newMapView;
        [SerializeField]                   private MapView         mapView;
        [SerializeField]                   private InspectorView   inspectorView;
        [SerializeField]                   private PaletteView     paletteView;
        [SerializeField]                   private QueueEditorView queueEditorView;
        [SerializeField]                   private LayerFilterView layerFilterView;
        [SerializeField]                   private ItemDatabaseSO  itemDatabaseSO;

        [Header("Controls")] [SerializeField] private Button       toggleQueueEditorButton;
        [SerializeField]                      private Button       saveButton;
        [SerializeField]                      private Button       loadButton;
        [SerializeField]                      private Button       newMapButton;
        [SerializeField]                      private Button       testButton;
        [SerializeField]                      private Button       addRowColumnButton;
        [SerializeField]                      private Button       validateButton;
        [SerializeField]                      private TMP_Dropdown layerFilterDropdown;

        private MapEditorController _controller;
        private MapDataManager      _dataManager;

        public MapDataManager MapDataManager => _dataManager;

        void Start()
        {
            _dataManager = new MapDataManager();

            _controller = new MapEditorController();

            _controller.Initialize(_dataManager, Camera.main, newMapView, mapView, inspectorView, paletteView, queueEditorView, itemDatabaseSO, layerFilterView,
                saveButton, loadButton, newMapButton, addRowColumnButton, toggleQueueEditorButton, validateButton, layerFilterDropdown);

            if (toggleQueueEditorButton != null)
                toggleQueueEditorButton.onClick.AddListener(() =>
                {
                    bool isQueueEditorMode = _controller.ToggleQueueEditor();
                    toggleQueueEditorButton.GetComponentInChildren<TextMeshProUGUI>().text = isQueueEditorMode ? "Queue Editor" : "Map Editor";
                });

            if (saveButton != null)
                saveButton.onClick.AddListener(SaveMap);

            if (loadButton != null)
                loadButton.onClick.AddListener(LoadMap);

            if (newMapButton != null)
                newMapButton.onClick.AddListener(GoToNewMapView);

            if (testButton != null)
                testButton.onClick.AddListener(TestMap);

            if (addRowColumnButton != null)
                addRowColumnButton.onClick.AddListener(AddRowColumn);

            if (validateButton != null)
                validateButton.onClick.AddListener(ValidateMap);
        }

        void Update() { _controller?.Update(); }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _controller?.OnDestroy();
        }

        private void SaveMap()
        {
#if UNITY_EDITOR
            if (_dataManager.CurrentLevelData == null)
            {
                EditorUtility.DisplayDialog("Save Map", "There is no map data to save.", "OK");
                return;
            }

            var path = EditorUtility.SaveFilePanel("Save Level", "", "level.txt", "txt");

            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            var json = _dataManager.SaveMap();
            File.WriteAllText(path, json);

            EditorUtility.DisplayDialog("Save Map", "Map saved successfully!", "OK");
#endif
        }

        private void LoadMap()
        {
#if UNITY_EDITOR

            var path = EditorUtility.OpenFilePanel("Load Level", "", "txt");

            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            var json = File.ReadAllText(path);
            _dataManager.LoadMap(json);

            EditorUtility.DisplayDialog("Load Map", "Map loaded successfully!", "OK");
#endif
        }

        private void GoToNewMapView() { _controller.ShowNewMapView(); }

        private void AddRowColumn() { _controller.AddRowColumn(); }

        private void ValidateMap() { _controller.ValidateMap(); }

        private void TestMap()
        {
          
        }
    }
}