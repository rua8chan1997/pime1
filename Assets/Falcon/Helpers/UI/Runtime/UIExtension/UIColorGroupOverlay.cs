/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-07-28
*/

using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
 

namespace Falcon.Helpers.UI
{
    public class UIColorGroupOverlay : MonoBehaviour
    {
        private Color _overlayColor = new Color(1f, 1f, 1f, 1f); // Default: opaque white

        public List<Graphic> graphics = new List<Graphic>();

        private Dictionary<Graphic, Color> _originalGraphicColors = new Dictionary<Graphic, Color>();

        private void ChangeColorAllGraphic()
        {
            foreach (var g in graphics)
                if (g) g.color = _overlayColor;
        }

        /// <summary>
        /// Sets the overlay color via code and applies it immediately.
        /// </summary>
        /// <param name="color">The new overlay color.</param>
        public void SetOverlayColor(Color color)
        {
            _overlayColor = color;
            ChangeColorAllGraphic();
        }

        public void SetOverlayColor()
        {
            ChangeColorAllGraphic();
        }

        public void Scan()
        {
            graphics.Clear();
            _originalGraphicColors.Clear();

            graphics.AddRange(GetComponentsInChildren<Graphic>(true));

            CacheOriginalColors();
            ChangeColorAllGraphic();
        }

        public void CacheOriginalColors()
        {
            foreach (var g in graphics)
            {
                if (g && !_originalGraphicColors.ContainsKey(g))
                    _originalGraphicColors[g] = g.color;
            }
        }

        public void RestoreOriginalColors()
        {
            foreach (var g in graphics)
                if (g && _originalGraphicColors.TryGetValue(g, out var original))
                    g.color = original;
        }
        
        public void AddCanvasGroup()
        {
            if (!TryGetComponent<CanvasGroup>(out _))
            {
                gameObject.AddComponent<CanvasGroup>();
                Debug.Log("[UIColorGroupOverlay] CanvasGroup added.", this);
            }
            else
            {
                Debug.Log("[UIColorGroupOverlay] This GameObject already has a CanvasGroup.", this);
            }
        }
    }
}