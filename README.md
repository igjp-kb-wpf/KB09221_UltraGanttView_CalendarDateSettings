# UltraGanttView – 任意の日付を稼働日や非稼働日にする方法

UltraGanttView で、祝日や会社独自の休日を非稼働日にし、振替出勤日を稼働日にするサンプルです。
日付ごとの設定を表す `CalendarDateSettings` を作り、`IsWorkDay` プロパティに稼働か非稼働かを指定して、`UltraCalendarInfo.DateSettings` コレクションに追加します。
このサンプルでは、2022 年のゴールデンウィーク (4/29〜5/8) を非稼働日にし、5/14 (土) を稼働日にしています。

詳しい解説は、KB 記事「[UltraGanttView – 任意の日付を稼働日や非稼働日にする方法](https://kb.jp.infragistics.com/?p=9221)」を参照してください。

## ポイント

- [Form1.cs](KB9221_WinFormsApp1/Form1.cs): `Form1_Load` で、日付ごとに `CalendarDateSettings` を作成し、`IsWorkDay` を設定して `ultraCalendarInfo1.DateSettings` に追加しています。

## 実行方法

Visual Studio でソリューション `KB9221_WinFormsApp1.sln` を開いて実行してください。
ターゲットフレームワークは net6.0-windows で、NuGet パッケージ `Infragistics.WinForms.GanttView` 22.1.71 を使います。パッケージの復元には、Infragistics の NuGet フィードが必要です。
`dotnet build` でビルドできることを確認しています。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
