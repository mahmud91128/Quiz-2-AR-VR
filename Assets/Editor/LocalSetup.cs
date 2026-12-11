using UnityEditor;
using UnityEngine.SceneManagement;
using System.IO;

// Create editable assets once on a fresh import. Never overwrite an edited scene.
[InitializeOnLoad]
static class LocalSetup
{
    static LocalSetup() => EditorApplication.delayCall += Run;

    [MenuItem("Maze/Create missing scene")]
    static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += Run;
            return;
        }
        if (File.Exists("Assets/Scenes/MazeEscape.unity"))
        {
            if (File.Exists("BuildRuby.once") && !UnityEngine.Application.isBatchMode)
            {
                File.Move("BuildRuby.once","BuildRuby.started");
                EditorApplication.delayCall += MazeBuilder.Build;
            }
            return;
        }
        for (int i=0; i<SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty)
            {
                UnityEngine.Debug.LogWarning("Save your open scene, then choose Maze > Create missing scene.");
                return;
            }
        MazeBuilder.Create();
        if (File.Exists("MakeMaze.once"))
        {
            File.Move("MakeMaze.once","MakeMaze.started");
            EditorApplication.delayCall += MazeBuilder.Build;
        }
    }
}



