using UnityEngine;
namespace Survival
{
    public sealed class SurvivalGame : MonoBehaviour
    {
        private Crafting model;
        private bool paused, saved;
        private GUIStyle label;
        private void Awake()
        {
            MobileSettings.Apply();
            var camera = gameObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.04f, .08f, .13f);
        }
        private void StartGame() { model = new Crafting(); paused = false; saved = false; }
        private void OnApplicationFocus(bool focused)
        {
            if (!focused) OnApplicationPause(true);
        }

        private void OnApplicationPause(bool value) { if (value && model != null) paused = true; }
        private bool Button(float x, float y, string title) => GUI.Button(new Rect(x, y, 180, 65), title);
        private void OnGUI()
        {
            if (label == null) label = new GUIStyle(GUI.skin.label) { fontSize = 22, wordWrap = true };
            GUI.skin.button.fontSize = 20;
            GUI.skin.box.fontSize = 18;
            Rect safe = Screen.safeArea;
            float scale = Mathf.Min(safe.width / 1000f, safe.height / 600f);
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.center.x - 500 * scale, Screen.height - safe.center.y - 300 * scale, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            GUI.Label(new Rect(30, 20, 950, 60), "Survival Workshop", label);
            if (MobileSettings.Draw()) return;
            if (model == null)
            {
                GUI.Label(new Rect(30, 120, 920, 200), "Prepare an axe and two bandages. Gather wood, stone and fiber. An axe needs two wood and one stone. A bandage needs two fiber. Your pack holds sixteen items. Discard spare items to free space.", label);
                GUI.Label(new Rect(30, 340, 900, 60), "Best score " + PlayerPrefs.GetInt("Survival.best"), label);
                if (Button(30, 430, "Play")) StartGame();
                return;
            }
            bool won = model.Count(Item.Axe) >= 1 && model.Count(Item.Bandage) >= 2;
            bool lost = false;
            if (won || lost)
            {
                int score = won ? Mathf.Max(100, 1000) : 0;
                if (!saved) { PlayerPrefs.SetInt("Survival.best", Mathf.Max(score, PlayerPrefs.GetInt("Survival.best"))); PlayerPrefs.Save(); saved = true; }
                GUI.Label(new Rect(30, 150, 900, 80), won ? "Complete! Score " + score : "Try again", label);
                if (Button(30, 300, "Retry")) StartGame();
                if (Button(300, 300, "Main menu")) model = null;
                return;
            }
            if (paused)
            {
                if (Button(30, 200, "Resume")) paused = false;
                if (Button(300, 200, "Main menu")) model = null;
                return;
            }
            int i = 0;
            foreach (Item item in System.Enum.GetValues(typeof(Item)))
            {
                GUI.Label(new Rect(30 + i * 190, 160, 185, 60), item + " " + model.Count(item), label);
                if (i < 3) { if (Button(30 + i * 190, 250, "Gather " + item)) model.Gather(item, 1); }
                else { if (Button(30 + i * 190, 250, "Craft " + item)) model.Craft(item); }
                if (Button(30 + i * 190, 430, "Discard " + item)) model.Discard(item);
                i++;
            }
            GUI.Label(new Rect(30, 370, 900, 60), "Pack " + model.Used + "/" + Crafting.Capacity, label);
            if (Button(750, 510, "Pause")) paused = true;
        }
    }
}
