using UnityEngine;

public class ShowAim : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public int pointsCount = 25;
    public float timeStep = 0.06f;
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
        lineRenderer.textureMode = LineTextureMode.Tile;
        lineRenderer.material = CreateDashedMaterial();
    }

    public void ShowTrajectory(Vector2 startPos, Vector2 launchVelocity, float mass)
    {
        lineRenderer.enabled = true;
        lineRenderer.positionCount = pointsCount;
        for (int i = 0; i < pointsCount; i++)
        {
            float t = i * timeStep;
            Vector3 endPos = startPos + (launchVelocity / mass) * t + 0.5f * Physics2D.gravity * (t * t);
            lineRenderer.SetPosition(i, endPos);
        }
    }

    public void HideTrajectory()
    {
        lineRenderer.enabled = false;
    }
    Material CreateDashedMaterial()
    {
        var tex = new Texture2D(2, 1)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };
        tex.SetPixels(new[] { Color.blue, Color.clear });
        tex.Apply();
        return new Material(Shader.Find("Sprites/Default")){mainTexture = tex};

    }
}
