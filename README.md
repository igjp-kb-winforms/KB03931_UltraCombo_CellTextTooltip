# UltraCombo セル幅よりも長いセルテキストをツールチップに表示する

UltraCombo で、セルの幅に収まらない長いテキストを、ツールチップに表示するサンプルです。
`DisplayLayout.Override.TipStyleCell` プロパティを `Show` にすると、見切れているセルテキストがツールチップに表示されます。
C# 版と VB.NET 版の 2 つのプロジェクトを、それぞれのフォルダーに入れています。

詳しい解説は、KB 記事「[UltraCombo セル幅よりも長いセルテキストをツールチップに表示する](https://kb.jp.infragistics.com/?p=3931)」を参照してください。

## ポイント

- [Form1.cs](UltraCombo_TipStyleCell_CS/UltraCombo_TipStyleCell_CS/Form1.cs) (C#): `Form1_Load` でデータを割り当て、`TipStyleCell` に `TipStyle.Show` を設定しています。
- [Form1.vb](UltraCombo_TipStyleCell_VB/UltraCombo_TipStyleCell_VB/Form1.vb) (VB.NET): 同じ内容の VB.NET 版です。

## 実行方法

Visual Studio で、`UltraCombo_TipStyleCell_CS` (C#) または `UltraCombo_TipStyleCell_VB` (VB.NET) の各フォルダーにあるソリューション (`.sln`) を開いて実行してください。
ターゲットフレームワークは、どちらも .NET Framework 4.8 です。
Infragistics Windows Forms v20.1 のアセンブリ (`Infragistics4.*.v20.1`) への参照が必要です。サンプルには含まれていないため、該当する版の製品をインストールするか、参照を設定し直してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
