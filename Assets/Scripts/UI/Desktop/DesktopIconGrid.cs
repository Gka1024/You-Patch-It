
using System.Collections.Generic;
using UnityEngine;

public class DesktopIconGrid : MonoBehaviour
{
    [Header("Desktop")]
    [SerializeField] private RectTransform desktopRect;

    [Header("Grid")]
    [SerializeField] private Vector2 cellSize = new Vector2(100f, 100f);
    [SerializeField] private Vector2 padding = new Vector2(20f, 20f);

    private readonly List<DesktopIconDragHandler> icons = new();

    private int rowCount;
    private int columnCount;

    private void Awake()
    {
        UpdateGridSize();
    }

    private void Start()
    {
        // 등록된 아이콘을 현재 위치 기준으로 순서대로 배치
        foreach (DesktopIconDragHandler icon in icons)
        {
            if (icon != null)
                SnapIcon(icon, icon.RectTransform.anchoredPosition);
        }
    }

    private void UpdateGridSize()
    {
        rowCount = Mathf.Max(1, Mathf.FloorToInt(
            (desktopRect.rect.height - padding.y * 2f) / cellSize.y));

        columnCount = Mathf.Max(1, Mathf.FloorToInt(
            (desktopRect.rect.width - padding.x * 2f) / cellSize.x));
    }

    public void RegisterIcon(DesktopIconDragHandler icon)
    {
        if (!icons.Contains(icon))
            icons.Add(icon);
    }

    public void UnregisterIcon(DesktopIconDragHandler icon)
    {
        icons.Remove(icon);
    }

    public Vector2 GetGridPosition(int column, int row)
    {
        return new Vector2(
            padding.x + column * cellSize.x,
            -padding.y - row * cellSize.y
        );
    }

    public void SnapIcon(DesktopIconDragHandler icon, Vector2 targetPosition)
    {
        UpdateGridSize();

        Vector2 adjustedPosition = new Vector2(
            targetPosition.x - padding.x,
            -targetPosition.y - padding.y
        );

        int targetColumn = Mathf.Clamp(
            Mathf.RoundToInt(adjustedPosition.x / cellSize.x),
            0, columnCount - 1);

        int targetRow = Mathf.Clamp(
            Mathf.RoundToInt(adjustedPosition.y / cellSize.y),
            0, rowCount - 1);

        // 가장 가까운 빈 칸 탐색
        int bestColumn = -1;
        int bestRow = -1;
        float bestDistance = float.MaxValue;

        for (int row = 0; row < rowCount; row++)
        {
            for (int column = 0; column < columnCount; column++)
            {
                if (IsOccupied(column, row, icon))
                    continue;

                float distance =
                    Mathf.Pow(column - targetColumn, 2) +
                    Mathf.Pow(row - targetRow, 2);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestColumn = column;
                    bestRow = row;
                }
            }
        }

        if (bestColumn < 0)
            return;

        icon.SetGridPosition(bestColumn, bestRow);
    }

    private bool IsOccupied(int column, int row, DesktopIconDragHandler target)
    {
        foreach (DesktopIconDragHandler icon in icons)
        {
            if (icon == null || icon == target)
                continue;

            if (icon.Column == column && icon.Row == row)
                return true;
        }

        return false;
    }
}
