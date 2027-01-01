using System.Collections;
using TMPro;
using UnityEngine;

namespace BitWave_Labs.AnimatedTextReveal
{
    /// <summary>
    /// Reveals the text of a selected skin with fade in/out when triggered by a UI button.
    /// </summary>
    public class AnimateText : MonoBehaviour
    {
        private enum FadeMode { FadeIn, FadeOut, FadeInAndOut }

        [SerializeField] private AnimatedTextReveal animatedTextReveal;
        [SerializeField] private SkinData[] skins;
        [SerializeField] private FadeMode fadeMode = FadeMode.FadeInAndOut;
        [SerializeField] private float delayBeforeFadeOut = 1f;

        private Coroutine _activeCoroutine;

        /// <summary>
        /// Llama a este método desde el On Click () de cada botón pasando el índice de la skin.
        /// </summary>
        public void ShowSkin(int index)
        {
            if (skins == null || index < 0 || index >= skins.Length)
                return;

            ShowSkin(skins[index]);
        }

        /// <summary>
        /// Alternativa para llamarlo desde código (por ejemplo, desde SkinSelector).
        /// </summary>
        public void ShowSkin(SkinData skin)
        {
            if (skin == null || animatedTextReveal == null || animatedTextReveal.TextMesh == null)
                return;

            if (_activeCoroutine != null)
                StopCoroutine(_activeCoroutine);

            // Cambia skin.skinName por el campo/propiedad real de tu SkinData
            _activeCoroutine = StartCoroutine(PlaySkinFade(skin.skinName));
        }

        private IEnumerator PlaySkinFade(string line)
        {
            animatedTextReveal.TextMesh.alignment = TextAlignmentOptions.Center;
            animatedTextReveal.TextMesh.text = line;
            animatedTextReveal.TextMesh.ForceMeshUpdate(true, true);

            // Espera 1 frame para que TMP actualice caracteres y vértices antes del fade
            yield return null;

            if (fadeMode == FadeMode.FadeOut)
            {
                animatedTextReveal.SetAllCharactersAlpha(255);
                yield return StartCoroutine(animatedTextReveal.FadeText(false));
            }
            else
            {
                animatedTextReveal.SetAllCharactersAlpha(0);

                if (fadeMode is FadeMode.FadeIn or FadeMode.FadeInAndOut)
                    yield return StartCoroutine(animatedTextReveal.FadeText(true));

                if (fadeMode == FadeMode.FadeInAndOut)
                {
                    yield return new WaitForSeconds(delayBeforeFadeOut);
                    yield return StartCoroutine(animatedTextReveal.FadeText(false));
                }
            }

            _activeCoroutine = null;
        }
    }
}
