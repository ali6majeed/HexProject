using UnityEngine;

public class TileSelector : MonoBehaviour
{
    public Camera cam;
    public Material selectedMat;

    private Renderer lastSelected;
    private Material lastOriginalMat;

    void Awake()
    {
        if (!cam) cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                var rend = hit.collider.GetComponent<Renderer>();
                if (!rend) return;

                // ÑÌøÚ Çááí ŞÈá áãÇÏÊå ÇáÃÕáíÉ
                if (lastSelected && lastOriginalMat)
                    lastSelected.material = lastOriginalMat;

                // ÎÒøä ãÇÏÉ ÇáÌÏíÏ ÇáÃÕáíÉ
                lastSelected = rend;
                lastOriginalMat = rend.material;

                // ØÈøŞ ÇáÊÍÏíÏ
                if (selectedMat)
                    rend.material = selectedMat;
            }
        }
    }
}