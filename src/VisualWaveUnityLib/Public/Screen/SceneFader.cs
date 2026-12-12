using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


namespace VisualWaveUnityLib
{
    /// <summary>
    /// The move from one scene to the next through black: the screen goes dark, the next scene is
    /// loaded behind it, a short beat, and the screen comes up on it.
    ///
    /// A screen-wide black image on a canvas that outlives the scene change, which also takes the clicks
    /// while it is up so nothing is pressed mid-way. On unscaled time, so a paused game still moves.
    /// </summary>
    public sealed class SceneFader : MonoBehaviour
    {
        private const float FadeOutTime = 0.38f;
        private const float HoldTime = 0.14f;
        private const float FadeInTime = 0.38f;

        /// <summary>
        /// Where the black sits among the overlay canvases. Set before the first fade; keep it under
        /// whatever has to stay usable during one, a pause menu for instance.
        /// </summary>
        public static int SortingOrder { get; set; } = 32000;

        private static SceneFader s_instance;

        private Image m_black;
        private bool m_bisWaitingForScene;
        private Coroutine m_fadeIn;

        /// <summary>
        /// Fading out, or black, or fading in: the screen is not to be pressed.
        /// </summary>
        public static bool BIsBusy
        {
            get
            {
                return s_instance != null && s_instance.m_black != null && s_instance.m_black.raycastTarget;
            }
        }

        /// <summary>
        /// To black, then the scene, then back up on it.
        /// </summary>
        public static void LoadScene(string sceneName)
        {
            Run(() => SceneManager.LoadScene(sceneName));
        }

        /// <summary>
        /// To black, then whatever loads the next scene (the loading screen, say), then back up on
        /// whichever scene comes in next.
        /// </summary>
        public static void Run(Action loadNext)
        {
            SceneFader fader = GetOrCreate();
            if (fader.m_bisWaitingForScene)
            {
                return;
            }

            fader.StartCoroutine(fader.FadeOutThen(loadNext));
        }

        /// <summary>
        /// Only the fade to black, for a caller that brings in the next scene itself once it is dark.
        /// The fade back up still follows the next scene load.
        /// </summary>
        public static IEnumerator FadeOut()
        {
            SceneFader fader = GetOrCreate();
            fader.StopFadeIn();
            fader.m_bisWaitingForScene = true;
            yield return fader.Fade(fader.m_black.color.a, 1.0f, FadeOutTime);
        }

        /// <summary>
        /// To black over the scene as it is, for something done in the scene behind it (going back to an
        /// earlier line, say). FadeInInPlace brings the screen back up.
        /// </summary>
        public static IEnumerator FadeOutInPlace()
        {
            SceneFader fader = GetOrCreate();
            fader.StopFadeIn();
            yield return fader.Fade(fader.m_black.color.a, 1.0f, FadeOutTime);
        }

        /// <summary>
        /// Back up from FadeOutInPlace's black, after the same short beat as after a scene change.
        /// </summary>
        public static void FadeInInPlace()
        {
            SceneFader fader = GetOrCreate();
            fader.StopFadeIn();
            fader.m_fadeIn = fader.StartCoroutine(fader.FadeIn());
        }

        private static SceneFader GetOrCreate()
        {
            if (s_instance != null)
            {
                return s_instance;
            }

            GameObject root = new GameObject("SceneFader");
            DontDestroyOnLoad(root);

            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            root.AddComponent<GraphicRaycaster>();

            GameObject blackObject = new GameObject("Black", typeof(RectTransform));
            blackObject.transform.SetParent(root.transform, false);
            RectTransform rect = blackObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            s_instance = root.AddComponent<SceneFader>();
            s_instance.m_black = blackObject.AddComponent<Image>();
            s_instance.m_black.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
            s_instance.m_black.raycastTarget = false;

            SceneManager.sceneLoaded += s_instance.OnSceneLoaded;
            return s_instance;
        }

        public void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void StopFadeIn()
        {
            if (m_fadeIn != null)
            {
                StopCoroutine(m_fadeIn);
                m_fadeIn = null;
            }
        }

        private IEnumerator FadeOutThen(Action loadNext)
        {
            StopFadeIn();
            m_bisWaitingForScene = true;
            yield return Fade(0.0f, 1.0f, FadeOutTime);
            loadNext?.Invoke();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!m_bisWaitingForScene || mode != LoadSceneMode.Single)
            {
                return;
            }

            m_bisWaitingForScene = false;
            if (m_fadeIn != null)
            {
                StopCoroutine(m_fadeIn);
            }
            m_fadeIn = StartCoroutine(FadeIn());
        }

        private IEnumerator FadeIn()
        {
            // The new scene draws its first frame under the black before it comes up.
            yield return null;
            for (float time = 0.0f; time < HoldTime; time += Time.unscaledDeltaTime)
            {
                yield return null;
            }

            yield return Fade(1.0f, 0.0f, FadeInTime);
            m_fadeIn = null;
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            m_black.raycastTarget = true;
            for (float time = 0.0f; time < duration; time += Time.unscaledDeltaTime)
            {
                SetAlpha(Mathf.Lerp(from, to, Mathf.SmoothStep(0.0f, 1.0f, time / duration)));
                yield return null;
            }
            SetAlpha(to);
            m_black.raycastTarget = to > 0.0f;
        }

        private void SetAlpha(float alpha)
        {
            Color color = m_black.color;
            color.a = alpha;
            m_black.color = color;
        }
    }
}
