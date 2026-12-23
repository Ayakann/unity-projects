
using UnityEngine;

public class CarColorController : MonoBehaviour
{
    public GameObject[] colorParts;

    private void ChangeColor(Color newColor)
    {
        foreach (GameObject part in colorParts)
        {
            if (part == null) continue;

            Renderer[] renderers =
                part.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer rend in renderers)
            {
                Material[] materials = rend.materials;

                foreach (Material mat in materials)
                {
                    if (mat.HasProperty("_BaseColor"))
                        mat.SetColor("_BaseColor", newColor);
                    else if (mat.HasProperty("_Color"))
                        mat.SetColor("_Color", newColor);
                }
            }
        }
    }

    public void SetRed()
    {
        ChangeColor(Color.red);
    }

    public void SetBlue()
    {
        ChangeColor(Color.blue);
    }

    public void SetBlack()
    {
        ChangeColor(Color.black);
    }

    public void SetWhite()
    {
        ChangeColor(Color.white);
    }
}
