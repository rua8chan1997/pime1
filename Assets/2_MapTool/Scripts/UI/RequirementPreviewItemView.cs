using TMPro;
using UnityEngine;

namespace MapTool.UI
{
    public class RequirementPreviewItemView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer itemIcon;
        [SerializeField] private TMP_Text _requireId;
        [SerializeField] private TMP_Text _matchedAt;

        public void SetIcon(Sprite icon)
        {
            itemIcon.sprite = icon;
        }

        public void SetRequireId(int id, int order, int matchedAt = 0, int layer = 0){
            _requireId.text = $"{order} - {id}";
            _matchedAt.text = $"Matched At:{matchedAt}\nLayer:{layer}";
        }
    }
}
