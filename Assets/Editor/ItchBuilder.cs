using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Profile;
using UnityEngine;
using UnityEngine.Networking;
using static System.Net.WebRequestMethods;
public class ItchBuilder : EditorWindow
{
    [MenuItem("Builds/Itch Build #b")]
    public static void Create()
    {
        GetWindow<ItchBuilder>(true);
    }
    public string path;
    public string projectName;
    public string gamePrefKey => projectName + "itchname";
    public string userPrefKey => "itchname";
    public string buildLocationPrefKey => projectName + "buildLocation";
    public string butlerLocationPrefKey => "butlerpath";
    public string butlerPath;
    public string BuildLocation => path + BuildLocationExtras;
    public string FullBuildLocation => path + BuildLocationExtras + "/" + Application.productName + ".exe";
    public string BuildLocationExtras => "/" + projectName + mainEXT;
    public string ItchCode => $"{itchName}/{itchGameName}:{mainEXT}";
    public string itchGameName;
    public string itchName;
    public Texture2D Logo, Pink;
    GUIStyle BigButton, Backing, BiggerText;
    private void OnEnable()
    {
        minSize = new Vector2(500, 500);
        List<string> parts = Application.dataPath.Split("/").ToList();
        parts.Remove("Assets");
        projectName = parts[parts.Count - 1];

        path = EditorPrefs.GetString(buildLocationPrefKey, "");
        if (path == "")
        {
            parts.Remove(projectName);
            path = string.Join("/", parts);
        }


        itchGameName = EditorPrefs.GetString(gamePrefKey, "");

        itchName = EditorPrefs.GetString(userPrefKey, "");

        butlerPath = EditorPrefs.GetString(butlerLocationPrefKey, "");
        checkExists();
        displayTag();

    }
    string tag;
    async void displayTag()
    {
        tag = await WebTextReader.Read();
        Repaint();
    }
    void chooseButlerPathGUI()
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Label("Butler Path:", GUILayout.Width(70));

            string last = butlerPath;
            using (new EditorGUI.DisabledGroupScope(true))
            {
                butlerPath = GUILayout.TextField(butlerPath);
            }


            if (GUILayout.Button("Select in Explorer", GUILayout.ExpandWidth(false)))
            {
                string x = EditorUtility.OpenFilePanel("Select Butler", "Downloads", "exe");
                if (x != "") butlerPath = x;
            }

            if (last != butlerPath)
            {
                EditorPrefs.SetString(butlerLocationPrefKey, butlerPath);
                checkExists();
            }
        }
    }
    bool butlerExists;
    void checkExists()
    {
        if (butlerPath == "")
        {
            butlerExists = false;
            return;
        }
        butlerExists = System.IO.File.Exists(butlerPath);
    }
    void noButlerFound()
    {

        GUILayout.Label("Thanks for using my fun little tool!");
        GUILayout.Label("First you need to download and unzip the itch.io butler");


        if (GUILayout.Button("Go to download page")) Application.OpenURL("https://itchio.itch.io/butler");
        GUILayout.Label("(You likely want Windows 64 bit)");

        GUILayout.Space(30);

        GUILayout.Label("Once you have done that, select the path");
        chooseButlerPathGUI();


    }
    bool debugOpen;
    private void OnGUI()
    {

        if (BigButton == null)
        {
            BigButton = new GUIStyle(GUI.skin.button);
            BigButton.fontSize += 6;

            Backing = new GUIStyle(GUI.skin.label);
            Backing.normal.background = Pink;

            BiggerText = new GUIStyle(GUI.skin.label);
            BiggerText.fontSize += 2;
        }
        using (new GUILayout.HorizontalScope(GUILayout.Width(position.width - 2)))
        {
            using (new GUILayout.HorizontalScope(Backing, GUILayout.MaxWidth(position.width - 5), GUILayout.Height(80)))
            {
                GUILayout.FlexibleSpace();
                GUILayout.Box(new GUIContent(Logo), GUI.skin.label, GUILayout.MaxHeight(70));
                GUILayout.FlexibleSpace();
            }
            GUILayout.Space(5);
        }
        GUILayout.Space(15);

        if (!butlerExists)
        {
            noButlerFound();
            return;
        }




        using (new GUILayout.VerticalScope(GUI.skin.GetStyle("HelpBox")))
        {
            using (new GUILayout.HorizontalScope())
            {
                GUILayout.Label("Butler path: " + butlerPath);
                if (GUILayout.Button("Clear", GUILayout.ExpandWidth(false)))
                {
                    butlerPath = "";
                    butlerExists = false;
                }
            }

            GUILayout.Space(10);

            // form for user URL
            if (itchName == "") EditorGUILayout.HelpBox("Itch name must be populated", MessageType.Error);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Itch URL:", GUILayout.Width(200));


                string i = GUILayout.TextField(itchName, GUILayout.MinWidth(40));
                if (i != itchName)
                {
                    itchName = i;
                    EditorPrefs.SetString(userPrefKey, itchName);
                }
                GUILayout.Space(-4);
                GUILayout.Label(".itch.io");

                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Check")) Application.OpenURL("https://" + itchName + ".itch.io");
            }

            GUILayout.Space(20);

            // form for game URL
            if (itchGameName == "") EditorGUILayout.HelpBox("Project URL must be populated", MessageType.Error);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Game URL:", GUILayout.Width(200));

                GUILayout.Label(itchName + ".itch.io/", GUILayout.ExpandWidth(false));
                GUILayout.Space(-4);
                string i = GUILayout.TextField(itchGameName, GUILayout.MinWidth(40));
                if (i != itchGameName)
                {
                    itchGameName = i;
                    EditorPrefs.SetString(gamePrefKey, itchGameName);
                }

                GUILayout.FlexibleSpace();

                if (GUILayout.Button("Check")) Application.OpenURL("https://" + itchName + ".itch.io/" + itchGameName);
            }
            GUILayout.Space(20);

            // form for build path
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Build Path:", GUILayout.Width(200));
                string i = GUILayout.TextField(path);
                if (i != path)
                {
                    path = i;
                    EditorPrefs.SetString(buildLocationPrefKey, path);
                }
                GUILayout.Space(-4);
                GUILayout.Label(BuildLocationExtras);
                GUILayout.FlexibleSpace();
            }
        }
        GUILayout.Space(10);



        using (new GUILayout.VerticalScope(GUI.skin.GetStyle("HelpBox")))
        {
            debugOpen = EditorGUILayout.BeginFoldoutHeaderGroup(debugOpen, "Debug data");
            if (debugOpen)
            {
                GUILayout.Label("Building as: " + FullBuildLocation);
                GUILayout.Label("Deploying to: " + itchName + ".itch.io/" + itchGameName);
                GUILayout.Label("... as channel: " + ItchCode);
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
        }

        GUILayout.FlexibleSpace();

        //Button
        if (GUILayout.Button($"BUILD ({mainEXT})", BigButton, GUILayout.Height(60))) BuildAndUpload(EditorUserBuildSettings.activeBuildTarget);

        if (tag == "")
        {
            GUILayout.Space(30);
        }
        else
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                GUILayout.Label(tag);
                GUILayout.Space(30);
            }

        }
    }
    bool lastWasSuccesful;
    public void BuildAndUpload(BuildTarget target)
    {
        // Establish path
        string p = BuildLocation;
        if (Directory.Exists(p))
        {
            Directory.Delete(p, true);
        }
        int sceneCount = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        string[] scenes = new string[sceneCount];
        for (int i = 0; i < sceneCount; i++)
        {
            scenes[i] = UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i);
        }
        // Build
        UnityEditor.Build.Reporting.BuildReport r = BuildPipeline.BuildPlayer(new BuildPlayerOptions()
        {
            scenes = scenes,
            locationPathName = FullBuildLocation,
            target = target
        });

        if (r.summary.totalErrors != 0)
        {
            UnityEngine.Debug.LogError("Deployment aborted");
            return;
        }
        Log("Build Succesful to " + BuildLocation);

        // Upload
        string process = $"/c {butlerPath} push \"{p}\" {ItchCode}";

        ProcessStartInfo pr = new ProcessStartInfo()
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            FileName = "CMD.exe",
            Arguments = process,

        };

        Process pro = new Process()
        {
            EnableRaisingEvents = true,
            StartInfo = pr
        };

        Log("Running in CMD: " + process);
        EditorUtility.DisplayProgressBar("Uploading to itch.io", "itch.io butler active", 1);
        pro.Start();
        pro.WaitForExit();
        if (pro.ExitCode == 0) Log($"Deployment Successful to {ItchCode}");
        else UnityEngine.Debug.LogError(lastWasSuccesful ? "Error in deployment: try again in a few seconds" : "Error in deployment: check itch.io URL and game URL");

        lastWasSuccesful = pro.ExitCode == 0;

        EditorUtility.ClearProgressBar();

    }
    static void Log(object dat)
    {
        UnityEngine.Debug.Log(dat);
    }
    string mainEXT => GetExtensionFromBuildtype(EditorUserBuildSettings.activeBuildTarget);
    public string GetExtensionFromBuildtype(BuildTarget target)
    {
        switch (target)
        {

            case BuildTarget.StandaloneWindows:
                return "windows";
            case BuildTarget.iOS:
                return "mac";
            case BuildTarget.Android:
                return "android";
            case BuildTarget.StandaloneWindows64:
                return "windows";
            case BuildTarget.WebGL:
                return "webgl";
            case BuildTarget.StandaloneLinux64:
                return "linux";

        }
        return "Build";
    }
}



public static class WebTextReader
{
    static void Log(object dat)
    {
        UnityEngine.Debug.Log(dat);
    }
    public static async Task<string> Read(string url = "https://linktr.ee/lukeraygamedev")
    {
        UnityWebRequest request = UnityWebRequest.Get(url);

        await request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string content = request.downloadHandler.text;

            return content.Split("$%$")[1];
        }
        else
        {
            UnityEngine.Debug.LogError("Error: " + request.error);
            return "";
        }
    }
}