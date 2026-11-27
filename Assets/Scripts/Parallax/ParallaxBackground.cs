using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private Camera mainCamera;
    private float lastCameraPositionX;
    private float cameraHalfWidth;
    [SerializeField] private ParallaxLayer[] backgroundLayers;

    private void Awake()
    {
        mainCamera = Camera.main;
        cameraHalfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        InitializeLayers();
    }

    private void FixedUpdate()
    {
        float currentCmaeraPositionX = mainCamera.transform.position.x;
        float distanceToMove = currentCmaeraPositionX - lastCameraPositionX;
        lastCameraPositionX = currentCmaeraPositionX;

        float cameraLeftEdge = currentCmaeraPositionX - cameraHalfWidth;
        float cameraRightEdge = currentCmaeraPositionX + cameraHalfWidth;


        foreach (ParallaxLayer layer in backgroundLayers)
        {
           layer.Move(distanceToMove);
           layer.LoopBackground(cameraLeftEdge, cameraRightEdge);
        }
    }

    private void InitializeLayers()
    {
        foreach (ParallaxLayer layer in backgroundLayers)
        {
            layer.calcuateImageWidth();
        }
    }
}
