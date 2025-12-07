using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class DragWorld_FixHide : MonoBehaviour
{
    private Camera cam;
    private Vector3 offset;
    private Vector3 startPos;
    private SpriteRenderer sr;

    [Header("Set dari Inspector")]
    public Transform barBawah;          // drag BarBawah ke sini
    public bool matchWidth = true;
    public bool keepAspect = true;
    public Vector3 extraScale = Vector3.one;
    public float snapTolerance = 1.0f;

    void Start()
    {
        cam = Camera.main;
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.position;
    }

    void OnMouseDown()
    {
        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;
        offset = transform.position - mouseWorld;
    }

    void OnMouseDrag()
    {
        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;
        transform.position = mouseWorld + offset;
    }

    void OnMouseUp()
    {
        if (barBawah == null)
        {
            transform.position = startPos;
            return;
        }

        // cek jarak sebelum snap
        float dist = Vector2.Distance(transform.position, barBawah.position);
        if (dist > snapTolerance)
        {
            transform.position = startPos;
            return;
        }

        // ambil SpriteRenderer BarBawah (jika ada)
        SpriteRenderer barSr = barBawah.GetComponent<SpriteRenderer>();

        // 1) match ukuran (lebar) jika diminta
        if (matchWidth && sr != null && barSr != null)
        {
            float barWidth = barSr.bounds.size.x;
            float btnWidth = sr.bounds.size.x;
            if (btnWidth > 0.0001f)
            {
                float scaleFactor = barWidth / btnWidth;
                if (keepAspect)
                    transform.localScale = transform.localScale * scaleFactor;
                else
                {
                    Vector3 sc = transform.localScale;
                    sc.x *= scaleFactor;
                    transform.localScale = sc;
                }
                transform.localScale = new Vector3(transform.localScale.x * extraScale.x,
                                                   transform.localScale.y * extraScale.y,
                                                   transform.localScale.z * extraScale.z);
            }
        }

        // 2) snap posisi ke BarBawah (tetap di root, JANGAN jadi child dari BarBawah)
        transform.position = new Vector3(barBawah.position.x, barBawah.position.y, transform.position.z);
        transform.SetParent(null); // pastikan tidak jadi child bar

        // 3) sembunyikan *visual* BarBawah dengan mematikan SpriteRenderer-nya saja
        if (barSr != null)
        {
            barSr.enabled = false; // **ini penting**: jangan SetActive(false) pada GameObject bar
        }

        // 4) pastikan Btn terlihat di depan (atur sortingOrder)
        if (barSr != null && sr != null)
        {
            sr.sortingLayerID = barSr.sortingLayerID;
            sr.sortingOrder = barSr.sortingOrder + 1;
        }
    }

    // optional helper untuk reset
    public void ResetToStart()
    {
        // aktifkan kembali bar jika perlu
        if (barBawah != null)
        {
            SpriteRenderer barSr = barBawah.GetComponent<SpriteRenderer>();
            if (barSr != null) barSr.enabled = true;
        }

        transform.SetParent(null);
        transform.position = startPos;
        transform.localScale = Vector3.one;
    }
}