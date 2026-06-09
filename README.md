# .NET + AWS CDK 入門教材

このリポジトリは、C# で書いた AWS CDK アプリを使って、低スペックな EC2 インスタンスを 1 台だけ作成する入門教材です。

## この教材で学べること

- .NET で CDK アプリを作る基本
- CDK CLI で synth/diff/deploy する流れ
- 最小構成の VPC + EC2 を安全に試す方法

このプロジェクトで作成されるものは次のとおりです。

- public subnet のみを持つ VPC
- 固定費がかかる NAT Gateway は作成しない構成
- t3.nano の EC2 インスタンス 1 台
- Session Manager で接続するための IAM ロール
- EC2 の InstanceId / PublicDnsName の CloudFormation Output

## バージョン固定ポリシー

- .NET は global.json で 10.0.203 に固定
- Node.js は .node-version で 22.16.0 に固定（nodenv 想定）
- AWS CDK CLI は package.json の devDependencies でローカル固定

## 前提条件

- .NET 10 SDK
- Node.js 22.16.0 と npm
- AWS CLI もしくは SDK が参照できる AWS 認証情報
- CDK を初回デプロイするリージョンに対する権限

## セットアップ

1. Node バージョンをこのプロジェクト向けに合わせる

```bash
nodenv local 22.16.0
nodenv rehash
node --version
```

2. CDK CLI をローカルインストールする

```bash
npm install
```

3. 動作確認をする

```bash
dotnet --version
node --version
cdk --version
npm run cdk -- --version
aws sts get-caller-identity
```

cdk が PATH 上で見つからない環境では、npm scripts 側を使ってください。

## 最短体験（まず 5 分）

```bash
dotnet build src
cdk synth
cdk diff
```

または npm scripts 経由:

```bash
dotnet build src
npm run synth
npm run diff
```

## dotnet と npm(cdk) の関係

この教材では、Node 側の CDK CLI が .NET 側の CDK アプリを呼び出して動きます。

- dotnet build src
	- C# コードをコンパイルして DLL を作る
	- コンパイル確認が主目的で、AWS への反映はしない
- dotnet run --project ...
	- C# の CDK アプリ本体を直接実行する
	- Program.cs の app.Synth() が実行され、テンプレート生成につながる
- cdk synth または npm run synth
	- Node の CDK CLI を起動する
	- cdk.json の app コマンドを通じて .NET アプリを実行し、テンプレートを生成する

処理の流れ:

```text
cdk synth (または npm run synth)
  -> CDK CLI (Node.js)
  -> cdk.json の app コマンド
  -> dotnet run --project ...
  -> C# CDK アプリが app.Synth() を実行
  -> cdk.out にテンプレート出力
```

## コマンドの意味（cdk 主体）

- cdk synth (npm run synth と同等)
	- CloudFormation テンプレートを生成する
	- AWS にはまだ作成しない
- cdk diff (npm run diff と同等)
	- 既存スタックと現在コードの差分を確認する
- cdk bootstrap (npm run bootstrap と同等)
	- CDK デプロイに必要な共通リソースを初回セットアップする
- cdk deploy (npm run deploy と同等)
	- 差分を CloudFormation 経由で AWS に反映する
- cdk destroy (npm run destroy と同等)
	- 作成したスタックを削除する

## 実践ステップ（教材本編）

### ステップ 1: ビルド

```bash
dotnet build src
```

必要なら restore を明示:

```bash
dotnet restore src
dotnet build src
```

### ステップ 2: dry-run（テンプレート生成）

```bash
cdk synth
```

または:

```bash
npm run synth
```

出力をファイルに保存する例:

```bash
cdk synth > template.yaml
```

### ステップ 3: 差分確認

```bash
cdk diff
```

または:

```bash
npm run diff
```

### ステップ 4: 初回 bootstrap

```bash
cdk bootstrap
```

特定環境を明示する場合:

```bash
cdk bootstrap aws://ACCOUNT_ID/REGION
```

例:

```bash
cdk bootstrap aws://123456789012/ap-northeast-1
```

npm scripts 経由:

```bash
npm run bootstrap -- aws://123456789012/ap-northeast-1
```

### ステップ 5: デプロイ

```bash
cdk deploy
```

確認プロンプト省略:

```bash
cdk deploy --require-approval never
```

npm scripts 経由:

```bash
npm run deploy -- --require-approval never
```

### ステップ 6: AWS 上で確認

確認対象:

- CloudFormation スタック
- VPC
- EC2 インスタンス
- IAM ロール

この EC2 は Session Manager 用ロールを持つため、SSH を開けなくても接続できます。

### ステップ 7: 後片付け

```bash
cdk destroy
```

または:

```bash
npm run destroy
```

## CDKアプリを直接実行する方法（任意）

このリポジトリ直下には .csproj がないため、ルートで dotnet run をそのまま実行すると失敗します。

実行する場合は対象プロジェクトを明示してください。

```bash
dotnet run --project src/LearnCdkWithDotnet/LearnCdkWithDotnet.csproj --framework net10.0
```

このコマンドは Program.cs の app.Synth() を実行し、CloudFormation テンプレートを生成します。

## ファイルの構成と説明

- global.json
	- 使用する .NET SDK を 10.0.203 に固定
- .node-version
	- nodenv で使用する Node.js を 22.16.0 に固定
- cdk.json
	- CDK がアプリをどう実行するかを定義
	- この教材では dotnet run --framework net10.0 を使う
- package.json
	- ローカル実行する CDK CLI (aws-cdk) と npm scripts を定義
- package-lock.json
	- ローカル依存バージョンを固定し、環境再現性を高める
- src/LearnCdkWithDotnet/LearnCdkWithDotnet.csproj
	- C# プロジェクト本体。TargetFramework は net10.0
- src/LearnCdkWithDotnet/Program.cs
	- エントリポイント。LearnCdkWithDotnetStack を生成して app.Synth() を呼ぶ
- src/LearnCdkWithDotnet/LearnCdkWithDotnetStack.cs
	- AWS リソース定義本体（VPC、IAM ロール、EC2）
- src/LearnCdkWithDotnet.sln
	- Visual Studio / dotnet CLI 用ソリューション

## よく使うコマンド

```bash
dotnet --version
dotnet build src
cdk --version
npm run cdk -- --version
cdk synth
npm run synth
cdk diff
npm run diff
cdk bootstrap
npm run bootstrap
cdk deploy
npm run deploy
cdk destroy
npm run destroy
```

## 注意点

- このプロジェクトは global.json により .NET 10 に固定されています。
- Node.js は .node-version により 22.16.0 に固定されています。
- cdk は Node.js ランタイム上で動作します。
- t3.nano は比較的小さいインスタンスですが、起動中は課金されます。
- NAT Gateway を作らないため、固定費を抑えやすい構成です。
- 本手順は npm install -g を使わず、ローカルインストールで再現できる構成です。