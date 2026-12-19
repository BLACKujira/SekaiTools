using UnityEngine;
using UnityEngine.UI;

namespace SekaiTools.UI.NicknameCountShowcase
{
    public class NCSScene_CountIntAllTypeC_ItemTotal : MonoBehaviour
    {
        [Header("Components")]
        public Graphic[] graphicsCharLColor;
        public Image imgCharLIcon;
        public Text txtTotal;
        public Text txtPercent;
        public RectTransform rtPercentBar;
        public Image imgPercentBarFill;
        [Header("Settings")]
        public IconSet charIconSet;
        public float minFillBarPercent = 0.030188679245283f;

        public void Initialize(int talkerId, string totalText, int total, int totalSerif)
        {
            foreach (var graphic in graphicsCharLColor)
            {
                graphic.color = ConstData.characters[talkerId].imageColor;
            }

            imgCharLIcon.sprite = charIconSet.icons[talkerId];

            txtTotal.text = totalText;
            float percent = (float)total / totalSerif;
            txtPercent.text = (percent * 100).ToString("00.00") + "%";

            imgPercentBarFill.fillAmount = Mathf.Max(percent, minFillBarPercent);
        }
    }
}