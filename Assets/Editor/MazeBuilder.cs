using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.IO;

public static class MazeBuilder
{
    const string ScenePath = "Assets/Scenes/MazeEscape.unity";
    static Sprite square, star, halo;
    static Color Ink(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out Color c); return c; }
    static GameObject Obj(string name, Transform parent=null)
    {
        var o = new GameObject(name);
        o.transform.SetParent(parent,false);
        return o;
    }

    // Generate high-resolution original sprites and import them at one unit each.
    static Sprite Art(string name, int kind)
    {
        string path = "Assets/Art/"+name+".png";
        int n = kind==0 ? 16 : 256;
        var tex = new Texture2D(n,n);
        for (int y=0;y<n;y++)
        for (int x=0;x<n;x++)
        {
            float u = (x+.5f)/n*2-1, v = (y+.5f)/n*2-1;
            Color c = Color.white;
            if (kind==1)
            {
                float a = Mathf.Repeat(Mathf.Atan2(u,v)+Mathf.PI/6, Mathf.PI/3)-Mathf.PI/6;
                float d = Mathf.Sqrt(u*u+v*v)*(Mathf.Cos(a)+.84f*Mathf.Abs(Mathf.Sin(a)));
                c = d>.99f ? Color.clear : d>.76f ? Ink("149951") : Ink("E7FFF1");
            }
            if (kind==2) c.a = Mathf.Pow(Mathf.Clamp01(1-u*u-v*v),1.6f);
            tex.SetPixel(x,y,c);
        }
        File.WriteAllBytes(path,tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = n;
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = false;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // Short synthesized plucked notes, stored as ordinary PCM WAV assets.
    static AudioClip Tune(string name,float beat,params int[] notes)
    {
        string path = "Assets/Audio/"+name+".wav";
        int len = Mathf.RoundToInt(22050*beat), size = len*notes.Length*2;
        using (var w = new BinaryWriter(File.Create(path)))
        {
            w.Write("RIFF".ToCharArray()); w.Write(size+36); w.Write("WAVEfmt ".ToCharArray());
            w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(22050);
            w.Write(44100); w.Write((short)2); w.Write((short)16);
            w.Write("data".ToCharArray()); w.Write(size);
            foreach(int note in notes)
            for(int i=0;i<len;i++)
            {
                float t=(float)i/len;
                float p=6.283185f*440*Mathf.Pow(2,(note-69)/12f)*i/22050;
                float env=Mathf.Min(1,t*30)*(1-t)*(1-t);
                w.Write((short)(env*12000*(Mathf.Sin(p)+.25f*Mathf.Sin(2*p)+.4f*Mathf.Sin(p/2))));
            }
        }
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    static SpriteRenderer Shape(Transform parent,string name,float x,float y,float w,float h,string color,int z,Sprite image=null)
    {
        var r=Obj(name,parent).AddComponent<SpriteRenderer>();
        r.sprite=image?image:square;
        r.color=Ink(color);
        r.sortingOrder=z;
        r.transform.localPosition=new Vector3(x,y,0);
        r.transform.localScale=new Vector3(w,h,1);
        return r;
    }

    static void Wall(Transform parent,string name,float x,float y,float w,float h,bool border=false)
    {
        var o=Shape(parent,name,x,y,w,h,border?"A34B9E":"299E59",3).gameObject;
        o.layer=8;
        o.AddComponent<BoxCollider2D>();
    }

    static EnemyMovement Enemy(Transform parent,string name,float size,float speed,float spin,params Vector2[] route)
    {
        var o=Obj(name);
        o.transform.position=route[0];
        var body=o.AddComponent<Rigidbody2D>();
        body.bodyType=RigidbodyType2D.Kinematic;
        body.interpolation=RigidbodyInterpolation2D.Interpolate;
        var trigger=o.AddComponent<CircleCollider2D>();
        trigger.isTrigger=true;
        trigger.radius=size*.43f;
        var e=o.AddComponent<EnemyMovement>();
        e.speed=speed;
        e.patrolPoints=route;
        Shape(o.transform,"Rotating star",0,0,size,size,"FFFFFF",5,star).gameObject.AddComponent<EnemyRotation>().degreesPerSecond=spin;
        PrefabUtility.SaveAsPrefabAssetAndConnect(o,"Assets/Prefabs/"+name+".prefab",InteractionMode.AutomatedAction);
        o.transform.SetParent(parent,true);
        return o.GetComponent<EnemyMovement>();
    }

    static RectTransform Rect(Transform parent,string name,float x,float y,float w,float h)
    {
        var t=(RectTransform)new GameObject(name,typeof(RectTransform)).transform;
        t.SetParent(parent,false);
        t.sizeDelta=new Vector2(w,h);
        t.anchoredPosition=new Vector2(x,y);
        return t;
    }

    static TMP_Text Label(Transform p,string text,float x,float y,float w,int size,string color="FFFFFF",bool left=false)
    {
        var t=Rect(p,text,x,y,w,size+16).gameObject.AddComponent<TextMeshProUGUI>();
        t.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        t.text=text;
        t.fontSize=size;
        t.fontStyle=FontStyles.Bold;
        t.color=Ink(color);
        t.alignment=left?TextAlignmentOptions.MidlineLeft:TextAlignmentOptions.Center;
        t.raycastTarget=false;
        return t;
    }

    static Button ButtonAt(Transform p,string title,float x,float y,int width,bool primary=true)
    {
        var o=Rect(p,title,x,y,width,62).gameObject;
        var img=o.AddComponent<Image>();
        img.color=Ink(primary?"FFDE38":"543C6C");
        var b=o.AddComponent<Button>();
        b.targetGraphic=img;
        b.navigation=new Navigation{mode=Navigation.Mode.None};
        Label(o.transform,title,0,0,width,24,primary?"291A39":"FFFFFF");
        return b;
    }

    static GameObject Panel(Transform p,string heading)
    {
        var bg=Rect(p,heading+" Panel",0,0,1020,764);
        bg.gameObject.AddComponent<Image>().color=Ink("160F27B8");
        var card=Rect(bg,"Card",0,0,550,320);
        card.gameObject.AddComponent<Image>().color=Ink("281D3B");
        Label(card,heading,0,75,520,58,"FFDE38");
        return bg.gameObject;
    }

    static UIManager Hud(Camera cam)
    {
        var root=Rect(null,"Interface",0,0,1050,1060);
        root.localScale=Vector3.one*.01f;
        var canvas=root.gameObject.AddComponent<Canvas>();
        canvas.renderMode=RenderMode.WorldSpace;
        canvas.worldCamera=cam;
        canvas.sortingOrder=30;
        root.gameObject.AddComponent<GraphicRaycaster>();
        var ui=root.gameObject.AddComponent<UIManager>();
        Obj("EventSystem").AddComponent<EventSystem>().gameObject.AddComponent<StandaloneInputModule>();
        Label(root,"MAZE ESCAPE",-264,463,490,47,"FFFFFF",true);
        Label(root,"MOVING ENEMY CHALLENGE",-264,414,490,21,"D6AEDF",true).characterSpacing=6;
        ui.lives=Label(root,"LIVES   3",208,444,210,31,"FFDE38");
        ui.clock=Label(root,"01:00",425,444,166,46);
        Label(root,"WASD  /  ARROWS     Move to the brown exit",-177,-448,664,23,"E1D4EE",true);
        ui.startGame=ButtonAt(root,"Start Game",382,-448,252);
        ui.pause=ButtonAt(root,"Pause",425,-448,166);
        ui.restart=ButtonAt(root,"Restart",238,-448,166,false);
        ui.paused=Panel(root,"PAUSED");
        ui.resume=ButtonAt(ui.paused.transform,"Resume",-112,-56,200);
        ui.resetPaused=ButtonAt(ui.paused.transform,"Restart",112,-56,200,false);
        ui.won=Panel(root,"YOU WIN!");
        ui.result=Label(ui.won.transform,"Result",0,4,500,25);
        ui.again=ButtonAt(ui.won.transform,"Restart",0,-81,235);
        ui.lost=Panel(root,"GAME OVER");
        ui.lossReason=Label(ui.lost.transform,"Reason",0,4,500,25);
        ui.retry=ButtonAt(ui.lost.transform,"Restart",0,-81,235);
        ui.Show(GameManager.Mode.Ready);
        return ui;
    }


    public static void Create()
    {
        foreach(string dir in new[]{"Art","Audio","Prefabs"})
            if(!AssetDatabase.IsValidFolder("Assets/"+dir)) AssetDatabase.CreateFolder("Assets",dir);
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        square=Art("Square",0);
        star=Art("Star",1);
        halo=Art("Light",2);
        var cam=Obj("Main Camera").AddComponent<Camera>();
        cam.tag="MainCamera";
        cam.transform.position=new Vector3(0,0,-10);
        cam.orthographic=true;
        cam.orthographicSize=5.35f;
        cam.backgroundColor=Ink("201731");
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.gameObject.AddComponent<AudioListener>();
        cam.gameObject.AddComponent<CameraFit>();
        var board=Obj("Maze").transform;
        Shape(board,"Floor",0,0,10,7.5f,"FFFFFF",-2);
        Wall(board,"North",0,3.62f,10.2f,.42f,true);
        Wall(board,"South",0,-3.62f,10.2f,.42f,true);
        Wall(board,"East",4.88f,0,.44f,7.65f,true);
        Wall(board,"West",-4.88f,0,.44f,7.65f,true);
        Wall(board,"Upper divider",-.5f,2.76f,.065f,1.34f);
        Wall(board,"Upper lane",-1.44f,1.58f,6.46f,.065f);
        Wall(board,"Left turn",-3.34f,.97f,.065f,1.27f);
        Wall(board,"Middle lane",1.66f,.43f,6.02f,.065f);
        Wall(board,"Lower lane",-1.22f,-.83f,6.94f,.065f);
        Wall(board,"Right turn",2.22f,-1.57f,.065f,1.54f);
        Wall(board,"Lower divider",-1.5f,-2.58f,.065f,1.72f);

        var finish=Obj("Finish").AddComponent<FinishPoint>();
        finish.transform.position=new Vector3(4.14f,2.73f);
        finish.glow=Shape(finish.transform,"Glow",0,0,1.66f,2,"FFCC55",0,halo);
        Shape(finish.transform,"Exit",0,0,1.04f,1.36f,"B87B58",1);
        var zone=finish.gameObject.AddComponent<BoxCollider2D>();
        zone.size=new Vector2(1.04f,1.36f);
        zone.isTrigger=true;

        var gm=Obj("Game Manager").AddComponent<GameManager>();
        var player=Shape(null,"Player",-4.13f,-2.96f,.55f,.55f,"FFE500",6);
        Shape(player.transform,"Gold edge",0,0,1.1f,1.1f,"EAB500",5);
        var rb=player.gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale=0;
        rb.freezeRotation=true;
        rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
        rb.interpolation=RigidbodyInterpolation2D.Interpolate;
        player.gameObject.AddComponent<BoxCollider2D>().size=Vector2.one*1.1f;
        gm.player=player.gameObject.AddComponent<PlayerMovement>();
        var enemies=Obj("Patrols").transform;
        gm.enemies=new[]{
            Enemy(enemies,"Horizontal",.61f,2.15f,44,new Vector2(-1.97f,-.20f),new Vector2(3.98f,-.20f)),
            Enemy(enemies,"Vertical",.86f,1.42f,-32,new Vector2(3.56f,-2.85f),new Vector2(3.56f,-.61f)),
            Enemy(enemies,"Rectangle",.53f,1.78f,57,new Vector2(3.88f,.83f),new Vector2(-2.74f,.83f),new Vector2(-2.74f,1.2f),new Vector2(3.88f,1.2f))
        };
        gm.ui=Hud(cam);
        gm.sound=Obj("Sound").AddComponent<AudioManager>();
        var music=gm.sound.music=gm.sound.gameObject.AddComponent<AudioSource>();
        gm.sound.effects=gm.sound.gameObject.AddComponent<AudioSource>();
        music.playOnAwake=gm.sound.effects.playOnAwake=false;
        music.loop=true;
        music.volume=.23f;
        music.clip=Tune("Circuit",.32f,57,64,69,72,64,69,76,72,53,60,65,69,72,69,65,60,55,62,67,71,74,71,67,62,52,59,64,67,71,67,64,59);
        gm.sound.hit=Tune("Hit",.07f,52,45,38);
        gm.sound.win=Tune("Win",.15f,60,64,67,72,76,79,84);
        gm.sound.loss=Tune("Loss",.23f,64,60,55,48);
        gm.sparks=Obj("Hit sparks").AddComponent<ParticleSystem>();
        var main=gm.sparks.main;
        main.playOnAwake=false;
        main.loop=false;
        main.startColor=Ink("FFB000");
        main.startSize=.087f;
        main.startLifetime=.34f;
        main.startSpeed=2;
        main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.useUnscaledTime=true;
        var emission=gm.sparks.emission;
        emission.enabled=false;
        var shape=gm.sparks.shape;
        shape.shapeType=ParticleSystemShapeType.Circle;
        shape.radius=.12f;
        var renderer=gm.sparks.GetComponent<ParticleSystemRenderer>();
        renderer.sortingOrder=10;
        var mat=new Material(Shader.Find("Sprites/Default"));
        AssetDatabase.CreateAsset(mat,"Assets/Art/Sparks.mat");
        renderer.sharedMaterial=mat;

        PlayerSettings.productName="Maze Escape - Moving Enemy Challenge";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1024;
        PlayerSettings.defaultScreenHeight=768;
        PlayerSettings.resizableWindow=true;
        EditorSceneManager.SaveScene(scene,ScenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Maze/Build Windows")]
    public static void Build()
    {
        if (!File.Exists(ScenePath)) Create();
        Directory.CreateDirectory("WindowsRuby");
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/RubyRun3D.unity","Assets/Scenes/MazeEscape3D.unity",ScenePath},"WindowsRuby/MazeEscape.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        Debug.Log("Maze build: "+report.summary.result);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Maze Windows build failed. Check the Unity Console.");
    }
}






