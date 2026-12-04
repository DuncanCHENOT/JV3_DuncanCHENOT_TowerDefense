using UnityEngine;

public class TurretSupport : MonoBehaviour
{
    [SerializeField] private Color hoverColor = Color.yellow;
    [SerializeField] private Color occupiedColor = Color.red;

    private GameObject turret;
    private Renderer rend;
    private Color baseColor;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    public bool HasTurret()
    {
        return turret != null;
    }

    public void Hover()
    {
        if (turret == null)
        {
            rend.material.color = hoverColor;
        }
        else
        {
            rend.material.color = occupiedColor;
        }
    }

    public void StopHover()
    {
        rend.material.color = baseColor;
    }
    
    public void BuildTurret(GameObject turretPrefab)
    {
        Vector3 position = transform.position + Vector3.up * (transform.localScale.y / 2f);
        turret = Instantiate(turretPrefab, position, Quaternion.identity);
    }
}
