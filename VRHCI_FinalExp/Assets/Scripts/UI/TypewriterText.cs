using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NightVoyage
{
    public sealed class TypewriterText : MonoBehaviour
    {
        private Text text;
        private Coroutine typing;

        public void Initialize(Text target)
        {
            text = target;
        }

        public void Play(string content, float charactersPerSecond)
        {
            if (typing != null)
            {
                StopCoroutine(typing);
            }
            typing = StartCoroutine(TypeRoutine(content, charactersPerSecond));
        }

        private IEnumerator TypeRoutine(string content, float charactersPerSecond)
        {
            text.text = string.Empty;
            float wait = 1f / Mathf.Max(1f, charactersPerSecond);
            for (int i = 0; i < content.Length; i++)
            {
                text.text += content[i];
                if (content[i] != ' ')
                {
                    yield return new WaitForSeconds(wait);
                }
            }
            typing = null;
        }
    }
}
