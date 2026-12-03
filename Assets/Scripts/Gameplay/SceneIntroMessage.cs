using System.Collections;
using UnityEngine;

namespace TheLastHome
{
    public class SceneIntroMessage : MonoBehaviour
    {
        public float delaySeconds = 0.05f;
        public string introTitle = "";
        [TextArea(4, 12)]
        public string introMessage = "";

        private IEnumerator Start()
        {
            float wait = Mathf.Min(delaySeconds, 0.05f);
            if (wait > 0f) yield return new WaitForSeconds(wait);
            else yield return null;

            if (string.IsNullOrWhiteSpace(introMessage) || EducationDialogUI.IsDialogOpen)
            {
                SceneStoryProgress.NotifyIntroClosed();
                yield break;
            }

            EducationDialogUI.ShowDialog(introTitle, introMessage, SceneStoryProgress.NotifyIntroClosed);
        }
    }
}
