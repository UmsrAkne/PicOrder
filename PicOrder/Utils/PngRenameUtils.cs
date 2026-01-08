using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace PicOrder.Utils;

/// <summary>
/// PNG ファイル名の一括リネームユーティリティ。
/// </summary>
public static class PngRenameUtils
{
    /// <summary>
    /// ListBox（等）に格納された順番に、ファイル名を「連番_元ファイル名.png」に変更します。
    /// 衝突回避のため、先に全ての対象ファイルを同一ディレクトリ内で一意な一時名に変更してから、目的の名前にリネームします。
    /// </summary>
    /// <param name="filePaths">対象 PNG ファイルのフルパス一覧（表示順）。null や空白、存在しないパスは無視しません（例外）。</param>
    /// <returns>リネーム後のフルパス一覧（入力と同じ順序）。</returns>
    /// <exception cref="ArgumentNullException">filePaths が null。</exception>
    /// <exception cref="ArgumentException">パスが空白・拡張子が .png ではない・重複が含まれる等の入力不備。</exception>
    /// <exception cref="FileNotFoundException">対象ファイルが存在しない。</exception>
    /// <exception cref="IOException">リネーム時の I/O 例外。</exception>
    public static IReadOnlyList<string> RenamePngFilesInListOrder(IList<string> filePaths)
    {
        if (filePaths == null)
        {
            throw new ArgumentNullException(nameof(filePaths));
        }

        // 検証と前処理（入力のまま例外にする方針。UI 側で try/catch してください）
        if (filePaths.Count == 0)
        {
            return Array.Empty<string>();
        }

        // 各要素のチェックと正規化
        var items = filePaths
            .Select((p, idx) => new { Path = p, Index = idx, })
            .ToList();

        foreach (var it in items)
        {
            if (string.IsNullOrWhiteSpace(it.Path))
            {
                throw new ArgumentException($"Index {it.Index}: パスが空白です。", nameof(filePaths));
            }

            var ext = Path.GetExtension(it.Path);
            if (!ext.Equals(".png", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"Index {it.Index}: PNG(.png) 以外が含まれています: {it.Path}", nameof(filePaths));
            }

            if (!File.Exists(it.Path))
            {
                throw new FileNotFoundException($"ファイルが見つかりません: {it.Path}", it.Path);
            }
        }

        // 同一ファイルの重複指定を弾く（リネーム手順が破綻するため）
        var dup = items
            .Select(x => Path.GetFullPath(x.Path))
            .GroupBy(x => x, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);

        if (dup != null)
        {
            throw new ArgumentException($"同一ファイルが重複して指定されています: {dup.Key}", nameof(filePaths));
        }

        // フェーズ1: すべて一意な一時名へ変更（ディレクトリ内で GUID ベース）
        var tempInfos = new List<(string OriginalPath, string OriginalBase, string Dir, string TempPath)>();
        foreach (var it in items)
        {
            var dir = Path.GetDirectoryName(it.Path) ?? string.Empty;
            var baseName = Path.GetFileNameWithoutExtension(it.Path);

            string tempPath;

            // 先頭にアンダースコアを付けてソート上も分かりやすく
            var tempName = $"_tmp_{Guid.NewGuid():N}.png";
            tempPath = Path.Combine(dir, tempName);

            File.Move(it.Path, tempPath);
            tempInfos.Add((it.Path, baseName, dir, tempPath));
        }

        // フェーズ2: 並び順の 0001_元名.png に変更（既存と衝突する場合は (n) サフィックス）
        var result = new string[tempInfos.Count];
        for (var i = 0; i < tempInfos.Count; i++)
        {
            var info = tempInfos[i];
            var indexPart = (i + 1).ToString("D4");
            var safeBase = info.OriginalBase; // 既存ファイル名から取得済み（有効なはず）

            var targetBase = $"{indexPart}_{safeBase}";
            var targetPath = Path.Combine(info.Dir, targetBase + ".png");

            if (File.Exists(targetPath))
            {
                // 並び替え対象外の既存ファイルと名前が衝突する可能性があるため、(n) を付けて回避
                var n = 1;
                string candidate;
                do
                {
                    candidate = Path.Combine(info.Dir, $"{targetBase}({n}).png");
                    n++;
                }
                while (File.Exists(candidate));

                targetPath = candidate;
            }

            File.Move(info.TempPath, targetPath);
            result[i] = targetPath;
        }

        return new ReadOnlyCollection<string>(result);
    }
}