using UnityEngine;
using UnityEngine.UI;

namespace TheLastHome
{
    public class GuideAboutUIView : MonoBehaviour
    {
        public GameObject rootOverlay;
        public Button closeButton;
        public ScrollRect contentScrollRect;

        [Header("Tabs")]
        public Button guideTabButton;
        public Image guideTabOutline;
        public Image guideTabFill;
        public Text guideTabLabel;
        public Outline guideTabLabelOutline;

        public Button creditsTabButton;
        public Image creditsTabOutline;
        public Image creditsTabFill;
        public Text creditsTabLabel;
        public Outline creditsTabLabelOutline;

        [Header("Tab Content")]
        public GameObject guideAboutGroup;
        public GameObject creditsGroup;
    }
}
