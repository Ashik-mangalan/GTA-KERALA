using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Loads one region scene at a time while keeping the bootstrap scene/player alive.</summary>
public class GtaKeralaWorldStreamer : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private string loadedRegionScene = "";
    private bool isLoading;

    public bool IsLoading => isLoading;
    public string CurrentRegionScene => string.IsNullOrEmpty(loadedRegionScene) ? "GTAKerala_Prototype" : loadedRegionScene;

    private void Awake()
    {
        if (!player)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject) player = playerObject.transform;
        }
    }

    public void TravelTo(string sceneName, Vector3 destination)
    {
        if (!isLoading && !string.IsNullOrEmpty(sceneName))
            StartCoroutine(LoadRegion(sceneName, destination));
    }

    private IEnumerator LoadRegion(string sceneName, Vector3 destination)
    {
        isLoading = true;
        if (!player)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject) player = playerObject.transform;
        }
        if (!player)
        {
            Debug.LogError("GTA KERALA World Streamer: Player tagged 'Player' was not found.");
            isLoading = false;
            yield break;
        }

        Scene target = SceneManager.GetSceneByName(sceneName);
        if (!target.IsValid() || !target.isLoaded)
        {
            AsyncOperation load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            if (load == null)
            {
                Debug.LogError("GTA KERALA World Streamer: Could not load region scene '" + sceneName +
                    "'. Make sure it is included in Build Settings.");
                isLoading = false;
                yield break;
            }
            while (!load.isDone) yield return null;
            target = SceneManager.GetSceneByName(sceneName);
        }

        if (target.IsValid() && target.isLoaded)
            SceneManager.SetActiveScene(target);

        GtaKeralaPlayerController playerController = player.GetComponent<GtaKeralaPlayerController>();
        GtaKeralaVehicle drivenVehicle = playerController ? playerController.CurrentVehicle : null;
        if (drivenVehicle)
        {
            drivenVehicle.transform.SetPositionAndRotation(destination, drivenVehicle.transform.rotation);
            SceneManager.MoveGameObjectToScene(drivenVehicle.gameObject, target);
        }
        else if (playerController)
        {
            playerController.TeleportTo(destination, player.rotation);
        }
        else
        {
            player.position = destination;
        }

        string previous = loadedRegionScene;
        loadedRegionScene = sceneName == "GTAKerala_Prototype" ? "" : sceneName;
        if (!string.IsNullOrEmpty(previous) && previous != sceneName)
        {
            Scene oldScene = SceneManager.GetSceneByName(previous);
            if (oldScene.IsValid() && oldScene.isLoaded)
            {
                AsyncOperation unload = SceneManager.UnloadSceneAsync(oldScene);
                if (unload != null) while (!unload.isDone) yield return null;
            }
        }
        isLoading = false;
    }
}