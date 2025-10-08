using UnityEngine;

public static class Bootstrapper {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Execure() => Object.DontDestroyOnLoad(Object.Instantiate(Resources.Load("Singletons")));
}
