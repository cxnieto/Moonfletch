using UnityEngine;
using UnityEngine.SceneManagement;

public class StageDirector : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        GameSettings.ApplyAudio();
        AudioDirector.Ensure();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (FindFirstObjectByType<GameManager>() == null) return;

        var go = new GameObject("StageDirector");
        go.AddComponent<StageDirector>().Apply(StageSession.Index, StageSession.Current);
        go.AddComponent<GameUi>();
    }

    private void Apply(int index, StageDefinition stage)
    {
        Camera view = Camera.main;
        Vector3 player = view != null ? view.transform.position : Vector3.zero;
        player.y = 0f;

        PlaceTarget(stage, out Vector3 target, out Vector3 forward);

        if (WindManager.Instance != null) WindManager.Instance.Configure(stage.windMin, stage.windMax);
        if (GameManager.Instance != null) GameManager.Instance.Configure(stage.arrows);

        TreeScatter trees = FindFirstObjectByType<TreeScatter>();
        if (trees != null) trees.SetPrefabs(PropScatter.LoadTrees());

        Ambience.Install(index, stage, target, forward);
        PropScatter.Install(1000 + index * 7919, player, target);
        ProceduralBow.Attach(view, FindFirstObjectByType<BowController>(), FindFirstObjectByType<AimReticle>());

        AudioDirector.SetWind(WindManager.Instance != null ? WindManager.Instance.Strength01 : 0f);
    }

    private static void PlaceTarget(StageDefinition stage, out Vector3 targetGround, out Vector3 forward)
    {
        targetGround = new Vector3(0f, 0f, stage.distance);
        forward = Vector3.forward;

        TargetScorer scorer = FindFirstObjectByType<TargetScorer>();
        Camera view = Camera.main;
        if (scorer == null || view == null) return;

        Transform target = scorer.transform;
        Transform root = target.parent != null ? target.parent : target;

        Vector3 flat = target.position - view.transform.position;
        flat.y = 0f;
        float current = flat.magnitude;
        forward = current > 0.01f ? flat / current : Vector3.forward;
        Vector3 delta = forward * (stage.distance - current);

        root.position += delta;
        if (KillCam.Instance != null) KillCam.Instance.Relocate(delta);

        Vector3 scale = target.localScale;
        target.localScale = new Vector3(stage.targetDiameter, scale.y, stage.targetDiameter);

        targetGround = new Vector3(target.position.x, 0f, target.position.z);
        Ambience.BuildStand(root, target, forward, stage.targetDiameter);

        if (stage.Moves)
            root.gameObject.AddComponent<TargetMover>()
                .Configure(Vector3.Cross(Vector3.up, forward), stage.moveAmplitude, stage.moveSpeed);
    }
}
