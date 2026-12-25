using System.Collections;
using TMPro;
using UnityEngine;

public class StatusBar : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private TMP_Text labelText;
    [SerializeField] private RectTransform trackRect;
    [SerializeField] private RectTransform fillRect;
    [SerializeField] private RectTransform iconRect;

    [Header("설정")]
    [SerializeField] private float animationDuration = 0.4f;

    [Tooltip("막대 양끝 둥근 부분의 반지름(px). 보통 막대 높이의 절반")]
    [SerializeField] private float capRadius = 9f;

    private float currentValue;
    private Coroutine animationRoutine;

    private void Awake()
    {
        if (trackRect == null || fillRect == null || iconRect == null)
            Debug.LogWarning("[StatusBar] trackRect / fillRect / iconRect 중 연결되지 않은 항목이 있음");
    }

    public void SetLabel(string labelValue)
    {
        if (labelText != null)
            labelText.text = labelValue;
    }

    public void SetValue(float normalizedValue)
    {
        StopAnimation();
        ApplyValue(Mathf.Clamp01(normalizedValue));
    }

    public void SetValueAnimated(float normalizedValue)
    {
        StopAnimation();

        if (!gameObject.activeInHierarchy)
        {
            ApplyValue(Mathf.Clamp01(normalizedValue));
            return;
        }

        animationRoutine = StartCoroutine(LoadValueAnimation(Mathf.Clamp01(normalizedValue)));
    }

    private IEnumerator LoadValueAnimation(float targetValue)
    {
        float startValue = currentValue;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            ApplyValue(Mathf.Lerp(startValue, targetValue, elapsed / animationDuration));
            yield return null;
        }

        ApplyValue(targetValue);
        animationRoutine = null;
    }

    private void ApplyValue(float normalizedValue)
    {
        currentValue = normalizedValue;

        if (trackRect == null || fillRect == null)
            return;

        float trackWidth = trackRect.rect.width;
        float movableWidth = Mathf.Max(0f, trackWidth - capRadius * 2f);

        // 둥근 끝의 중심 위치 (Track 왼쪽 기준)
        float capCenterX = capRadius + movableWidth * normalizedValue;

        // Fill은 둥근 끝까지 포함해 채움
        fillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, capCenterX + capRadius);

        if (iconRect != null)
        {
            // Fill 왼쪽 끝 기준 capCenterX 지점을 Icon 부모 로컬 좌표로 변환
            Vector3 capCenterWorld = fillRect.TransformPoint(
                new Vector3(fillRect.rect.xMin + capCenterX, fillRect.rect.center.y, 0f));
            RectTransform iconParent = iconRect.parent as RectTransform;
            Vector3 localPosition = iconParent.InverseTransformPoint(capCenterWorld);

            iconRect.localPosition = new Vector3(localPosition.x, localPosition.y, iconRect.localPosition.z);
        }
    }

    private void StopAnimation()
    {
        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
            animationRoutine = null;
        }
    }
}