using System;
using System.Collections.Generic;
using Game.Scripts.Level;
using UnityEngine;

namespace MapTool.Data
{
    [Serializable]
    public class GrillVisualMapping
    {
        public MechanicType type;
        public Sprite sprite;
    }

    [CreateAssetMenu(fileName = "GrillVisuals", menuName = "MapTool/Grill Visuals SO")]
    public class GrillVisualsSO : ScriptableObject
    {
        [SerializeField] private List<GrillVisualMapping> grillVisuals;

        private Dictionary<MechanicType, Sprite> _lookup;

        private void OnEnable()
        {
            _lookup = new Dictionary<MechanicType, Sprite>();
            foreach (var visual in grillVisuals)
            {
                if (!_lookup.ContainsKey(visual.type))
                {
                    _lookup.Add(visual.type, visual.sprite);
                }
            }
        }

        public Sprite GetSpriteFor(MechanicType type)
        {
            if (_lookup == null) OnEnable();
            
            _lookup.TryGetValue(type, out Sprite sprite);
            return sprite;
        }
    }
}
