namespace DB
{
	public static class WindowMessageIDEnum
	{
		private static readonly WindowMessageTableRecord[] records = new WindowMessageTableRecord[182]
		{
			new WindowMessageTableRecord(0, "EntryConfirmGuest", 0, 1, 3, "通知信息", "", "不使用账号进行游戏！可以吗？\n\n游戏的通关进度等信息都将无法保存", "", -1, ""),
			new WindowMessageTableRecord(1, "EntryDisplayPleaseWait", 0, 1, 4, "请稍候", "", "相邻玩家正在操作", "", -1, ""),
			new WindowMessageTableRecord(2, "EntryConfirmNewAime", 0, 1, 0, "ユーザーデータ作成を行いますか？", "", "Aimeでプレイするには、このカード・携帯電話に\nユーザーデータ作成を行う必要があります。(無料)\n\n<color=#FF0000>※すでにAimeでご利用中のカード・携帯電話からの\n\u3000データ移行先としては、使用できなくなります</color>\n\n【新規Aimeとして使用する場合】\nはいボタンを押してユーザーデータを作成してください。\n\n【データ移行先として使用する場合】\nいいえボタンを押した後、\n左上のアクセスコードボタンを押してください。", "", -1, ""),
			new WindowMessageTableRecord(3, "EntryConfirmNewUser", 0, 1, 3, "使用新账号进行游戏吗？", "", "可以观看教程并免费玩１首曲子哦！\n而且<color=#FF4000>双人游戏</color>的话<color=#FF4000>可以免费玩４首曲子哦</color>哦！", "", -1, ""),
			new WindowMessageTableRecord(4, "EntryConfirmExistingAime", 0, 0, 4, "通知信息", "", "用这个账号开始游戏吗？", "", -1, ""),
			new WindowMessageTableRecord(5, "EntryConfirmInheritAime", 0, 0, 3, "用这个账号开始游戏吗？", "", "現在のデータをmaimai でらっくす に引き継ぎます\n\n※引き継ぎ後にmaimai FiNALEをプレイしても、\nｍaimai でらっくす に更新データは反映されません", "", -1, ""),
			new WindowMessageTableRecord(6, "EntryConfirmNewAimeSp", 0, 1, 3, "用这个账号开始游戏吗？", "", "此账号在上次游戏后没有正常登出\n要使用游戏点数开始新的游戏吗？", "", -1, ""),
			new WindowMessageTableRecord(7, "EntryConfirmExistingAimeEvent", 0, 0, 4, "用这个账号开始游戏吗？", "", "由于目前处在大会模式，无法保存游戏结果", "", -1, ""),
			new WindowMessageTableRecord(8, "EntryConfirmExistingAimeOldUser", 1, 0, 4, "用这个账号开始游戏吗？", "", "由于版本不同，现在将数据继承至新版本\n※数据继承完成后，将无法在之前的版本游戏", "", -1, ""),
			new WindowMessageTableRecord(9, "EntryWaitPartner", 0, 1, 4, "正在等待其他玩家", "", "长按跳过倒计时键结束报名", "", -1, ""),
			new WindowMessageTableRecord(10, "EntryNoticeFelicaRegistration", 0, 1, 4, "INFORMATION", "", "この携帯電話はAimeとして利用できます\n(ユーザーデータは作成されておりません)", "", -1, ""),
			new WindowMessageTableRecord(11, "EntryConfirmFelicaSite", 0, 1, 3, "Aimeサービスサイトに登録しますか？", "", "Aimeサービスサイトに登録すると\n機種変更や紛失・故障などのトラブルが\n起きたときにデータを引き継ぐことができます", "", -1, ""),
			new WindowMessageTableRecord(12, "EntryConfirmAccessCode", 0, 1, 4, "アクセスコードを表示します", "", "Aime対応カードまたは対応携帯電話を\nAimeリーダーにタッチしてください", "", -1, ""),
			new WindowMessageTableRecord(13, "EntryErrorAimeUnknown", 0, 1, 4, "读取失败", "", "请重新读取", "", -1, ""),
			new WindowMessageTableRecord(14, "EntryErrorAimeLogin", 0, 1, 4, "该账号没有登出", "", "当前使用的账号没有正常登出\n请过15分钟后再试", "", -1, ""),
			new WindowMessageTableRecord(15, "EntryErrorAimeEventNew", 0, 1, 4, "需要登录账号", "", "由于目前处在大会模式，无法使用新账号登录", "", -1, ""),
			new WindowMessageTableRecord(16, "EntryErrorAimeEventInherit", 0, 1, 4, "需要进行数据继承的账号", "", "由于目前处在大会模式，无法进行数据继承", "", -1, ""),
			new WindowMessageTableRecord(17, "EntryErrorAimeVersion", 0, 1, 4, "游戏版本不同的账号", "", "在当前的版本中无法使用该账号进行游戏", "", -1, ""),
			new WindowMessageTableRecord(18, "EntryErrorAimeVersionInherit", 0, 1, 4, "该账号无法进行数据继承", "", "引き継ぎができるのは、maimai FiNALEを\nプレイしているAimeのみとなります", "", -1, ""),
			new WindowMessageTableRecord(19, "EntryErrorAimeNetwork", 0, 1, 4, "无法连接网络", "", "请重试", "", -1, ""),
			new WindowMessageTableRecord(20, "EntryErrorAimeFatal", 0, 1, 4, "无法使用当前账号游戏", "", "由于读卡器或机器的原因，无法读取该账号数据", "", -1, ""),
			new WindowMessageTableRecord(21, "EntryErrorAimeOverlap", 0, 1, 4, "当前正在使用该账号", "", "无法使用同一账号参加游戏", "", -1, ""),
			new WindowMessageTableRecord(22, "EntryErrorOldServerDown", 0, 1, 4, "服务器维护中", "", "目前无法进行账号的注册与继承", "", -1, ""),
			new WindowMessageTableRecord(23, "EntryDoneEntryTwoPlayer", 0, 1, 4, "双人游戏奖励！", "", "可玩乐曲已从３首增加至４首！", "", -1, ""),
			new WindowMessageTableRecord(24, "EntryDoneEntryTwoPlayerNew", 0, 1, 4, "双人游戏奖励！", "", "可免费游玩的乐曲已从１首增加至４首！", "", -1, ""),
			new WindowMessageTableRecord(25, "EntryDoneEntryDailyBonus", 0, 1, 4, "每日乐曲数增加的奖励！", "", "可玩乐曲已从３首增加至４首！", "", -1, ""),
			new WindowMessageTableRecord(26, "EntryDoneEntryWeekdayBonus", 0, 1, 4, "平日早得曲数UPボーナス！", "", "可玩乐曲已从３首增加至４首！", "", -1, ""),
			new WindowMessageTableRecord(27, "EntryErrorAccessCodeRead", 0, 1, 4, "読み込みに失敗しました", "", "Aimeとして利用可能なカード・携帯電話か確認の上、\n再度読み込みを試してください", "", -1, ""),
			new WindowMessageTableRecord(28, "EntryErrorAccessCodeRegistration", 0, 1, 4, "ユーザーデータ作成が必要です", "", "ユーザーデータ作成がされていないため、\nアクセスコードを表示できません\n\n※データ移行先として使用する場合は、\nカード裏に記載されているアクセスコードを確認し、\nAimeサービスサイトでデータ移行を行ってください。", "", -1, ""),
			new WindowMessageTableRecord(29, "PhotoNotRegistNet", 0, 1, 3, "关于上传", "", "需要登录舞萌DX官方公众号\r\n除了上传以外还可以进行游戏成绩确认哦！", "", -1, ""),
			new WindowMessageTableRecord(30, "PhotoUploadConfirm", 0, 0, 4, "要上传吗？", "", "单次游戏只可以上传1张", "", -1, ""),
			new WindowMessageTableRecord(31, "PhotoUploadContract", 0, 1, 0, "服务条款", "", "<align=\"left\">・您可以通过互联网将拍摄的照片上传到舞萌maimai DX网，并下载到您的终端上。\r\n请您意识到将会在互联网上发布自己的肖像以及拍摄到的周围环境，同时考虑照片的内容、可否上传或下载，并在判断后上传或下载。\r\n即使因客户上传照片以及使用或公开下载的照片而给客户自身带来麻烦或与第三方发生纠纷，造成损害，本公司也不承担责任。\r\n・无论何种理由，本公司可以随时删除显示的照片，并要求您或第三方删除。如果本公司要求您删除照片，您须立即删除照片。\r\n※一次游戏中只能上传一张照片。\r\n\r\n您同意上述内容吗？</align>", "", -1, ""),
			new WindowMessageTableRecord(32, "PhotoUploadDone", 0, 1, 3, "已接受上传请求", "", "上传后的照片请在舞萌DX官方公众号中进行确认", "", -1, ""),
			new WindowMessageTableRecord(33, "NameEntryDescription", 0, 1, 4, "请输入名字", "", "按「END」键完成输入", "", -1, ""),
			new WindowMessageTableRecord(34, "NameEntryConfirm", 0, 1, 4, "这个名字可以吗？", "", "※输入的名字会在游戏中以及舞萌DX官方公众号上公开", "", -1, ""),
			new WindowMessageTableRecord(35, "NameEntryNgwordInfo", 1, 2, 4, "名字已变更为“ｍａｉｍａｉ”", "", "输入的内容中包含屏蔽字", "", -1, ""),
			new WindowMessageTableRecord(36, "NameEntryNotEnteredInfo", 1, 2, 4, "名字已变更为“ｍａｉｍａｉ”", "", "没有输入名字，或只输入了空格符", "", -1, ""),
			new WindowMessageTableRecord(37, "NameEntryWelcomeInfo", 0, 0, 4, "欢迎来到“舞萌DX”！", "", "将使用该名字登录游戏", "", -1, ""),
			new WindowMessageTableRecord(38, "NameEntryTimeupInfo01", 1, 2, 3, "倒计时结束", "", "将采用已输入的名字信息", "", -1, ""),
			new WindowMessageTableRecord(39, "NameEntryTimeUpInfo02", 1, 2, 3, "倒计时结束", "", "由于输入的内容包含屏蔽字，\n名字将自动变更为“maimai”", "", -1, ""),
			new WindowMessageTableRecord(40, "NameEntryTimeUpInfo03", 1, 2, 3, "倒计时结束", "", "由于没有输入名字或只输入了空格符，\n名字将自动变更为“maimai”", "", -1, ""),
			new WindowMessageTableRecord(41, "PlayPreparationWait", 0, 2, 4, "", "", "请稍候", "", -1, ""),
			new WindowMessageTableRecord(42, "PlayPreparationCancel", 0, 2, 4, "已回到乐曲选择", "", "可以商量下玩哪首乐曲哦", "", 3000, ""),
			new WindowMessageTableRecord(43, "FreedomModeTimeUp", 0, 1, 4, "倒计时结束！", "", "没有剩余时间了\n结束乐曲播放", "", -1, ""),
			new WindowMessageTableRecord(44, "CollectionAttentionMaxFavorite", 1, 1, 4, "お気に入り登録枠がいっぱいです！", "", "お気に入り登録できるのは最大２０件までです\n登録済のコレクションはお気に入りリストで確認できます", "", 5000, ""),
			new WindowMessageTableRecord(45, "CollectionAttentionEmptyFavorite", 0, 1, 4, "", "", "お気に入り登録したコレクションはありません", "", 3000, ""),
			new WindowMessageTableRecord(46, "CollectionCategorySelectAnnounce", 0, 1, 3, "", "", "请选择想要设定的种类", "", -1, ""),
			new WindowMessageTableRecord(47, "CollectionSelectAnnounce", 0, 1, 3, "", "", "请选择想要设置的头像", "", -1, ""),
			new WindowMessageTableRecord(48, "CollectionGotoFavorite", 0, 1, 3, "", "", "1P<sprite name=left_arrow>ボタンでおきにいりに移動するよ\u3000おきにいりは最大で20件登録できます", "", -1, ""),
			new WindowMessageTableRecord(49, "CollectionGotoCollectionCustom", 0, 1, 3, "", "", "1P<sprite name=left_arrow>ボタンでコレクションカスタムに戻るよ", "", -1, ""),
			new WindowMessageTableRecord(50, "CollectionGetAnnounceInfo", 0, 1, 4, "", "", "详细信息可以在藏品定制中确认！", "", -1, ""),
			new WindowMessageTableRecord(51, "GhostDifficultyInfomation", 0, 0, 3, "友人对战", "", "对战结果会影响到你的“评级”哦！\n胜利的话可以增加“区域”中的移动距离！", "", -1, ""),
			new WindowMessageTableRecord(52, "NetworkErrorToGuest", 1, 1, 4, "网络连接错误", "", "网络连接发生错误\n开启游客模式进行游戏", "", 5000, ""),
			new WindowMessageTableRecord(53, "TutorialSelectInfo", 0, 1, 4, "", "", "要播放游戏操作说明吗？", "", -1, ""),
			new WindowMessageTableRecord(54, "TutorialEnter", 0, 1, 4, "", "", "开始进行游戏操作说明♪", "", -1, ""),
			new WindowMessageTableRecord(55, "TutorialExit", 0, 1, 4, "", "", "跳过游戏操作说明", "", -1, ""),
			new WindowMessageTableRecord(56, "NextTrackTips01", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(57, "NextTrackTips02", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(58, "NextTrackTips03", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(59, "NextTrackTips04", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(60, "NextTrackTips05", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(61, "NextTrackTips06", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(62, "NextTrackTips07", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(63, "NextTrackTips08", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(64, "NextTrackTips09", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(65, "NextTrackTips10", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(66, "NextTrackTips11", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(67, "NextTrackTips12", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(68, "NextTrackTips13", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(69, "NextTrackTips14", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(70, "NextTrackTips15", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(71, "NextTrackTips16", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(72, "NextTrackTips17", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(73, "NextTrackTips18", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(74, "NextTrackTips19", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(75, "NextTrackTips20", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(76, "NextTrackTips21", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(77, "NextTrackTips22", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(78, "NextTrackTips23", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(79, "NextTrackTips24", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(80, "NextTrackTips25", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(81, "NextTrackTips26", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(82, "NextTrackTips27", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(83, "NextTrackTips28", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(84, "NextTrackTips29", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(85, "NextTrackTips30", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(86, "NextTrackTips31", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(87, "NextTrackTips32", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(88, "NextTrackTips33", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(89, "NextTrackTips34", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(90, "NextTrackTips35", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(91, "NextTrackTips36", 0, 1, 3, "", "", "", "", -1, ""),
			new WindowMessageTableRecord(92, "IconPhotoContract", 0, 1, 0, "服务条款", "", "<align=\"left\">\n･拍摄的照片会作为头像在和舞萌DX 官方帐号以下场所\n 进行显示。请用户在确认无误的前提下同意并使用。\n\n      1）游戏进行时的个人信息\n      2）舞萌DX官方公众号的个人信息页面\n\n･即使发生因上传照片致使用户和第三方机构之间发生纠纷、\n 造成损失，本公司也概不负责。\n\n･本公司有权在任何情况任何时间将显示的照片删除。\n\n<align=\"center\">※最新拍摄的照片会覆盖之前的照片。\n\n<size=120%>请问同意上述内容吗？</size>", "", -1, ""),
			new WindowMessageTableRecord(93, "ClassicModeSelectMessage", 0, 1, 3, "クラシックモードではじめます", "", "となりのプレイヤーがクラシックモードを選択しました", "", -1, ""),
			new WindowMessageTableRecord(94, "CharacterSelectAutoMessage", 0, 1, 3, "", "", "选择移动力高的旅行伙伴", "", -1, ""),
			new WindowMessageTableRecord(95, "CardReadFailedMessage", 0, 1, 4, "通知信息", "", "カード読み込みに失敗しました\nもしくは使用できないカードです", "", -1, ""),
			new WindowMessageTableRecord(96, "CodeReadInsertCardMessage", 1, 1, 3, "通知信息", "", "カードが挿したままになっています\n忘れずにお持ち帰りください", "", 5000, ""),
			new WindowMessageTableRecord(97, "FreedomModeTerminationMessage", 0, 1, 4, "通知信息", "", "強制終了の操作を受け付けました\n制限時間をゼロにしますか？", "", -1, ""),
			new WindowMessageTableRecord(98, "DataSaveStart", 0, 0, 4, "与服务器通信中", "", "请耐心等待", "", -1, ""),
			new WindowMessageTableRecord(99, "DataSaveError", 1, 0, 4, "", "", "数据保存失败\n无法反映本次游戏成绩", "", -1, ""),
			new WindowMessageTableRecord(100, "TakeOverInfo01", 0, 1, 3, "プレイヤーデータの引き継ぎ①", "", "「maimai FiNALE」までの楽曲で本作でも\nプレイできる譜面は、以下のものが引き継がれます\n\n<align=\"left\">\u3000\u3000・達成率(100%以上は新システムに合わせて変換)\n\u3000\u3000・FULL COMBO/ALL PERFECTアイコン\n\u3000\u3000・SYNCアイコン(新システムに合わせて変換)\n\n\u3000\u3000※「maimai FiNALE」までのMASTER、\n\u3000\u3000\u3000Re:MASTER譜面は、全て解禁状態になります", "", -1, ""),
			new WindowMessageTableRecord(101, "TakeOverInfo02", 0, 1, 3, "プレイヤーデータの引き継ぎ②", "", "コレクションは、一部を除く下記のものが\n早朝の定期メンテナンス後に引き継がれます\n<align=\"left\">\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000・アイコン\n\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000・ネームプレート\n\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000・称号</align=\"left\">\n\n※引き継ぎが行われるのは、一度限りです", "", -1, ""),
			new WindowMessageTableRecord(102, "Warning", 1, 1, 4, "警告", "", "没有连接互联网\n无法游玩部分乐曲\n无法使用玩家账号", "", -1, ""),
			new WindowMessageTableRecord(103, "CodeReadFirst", 0, 1, 3, "でらっくすパスを使ってみよう！", "", "難易度MASTER解放など色々効果があるよ", "", -1, ""),
			new WindowMessageTableRecord(104, "CodeReadOutOfService", 0, 1, 3, "ブースト期間切れのでらっくすパス", "", "おまけ効果として、\nレーティング対象楽曲が見れるようになるよ\n\n別のAimeで使用しても同じ効果になるので、\n使ったことがない友達にプレゼントするのもオススメ！", "", -1, ""),
			new WindowMessageTableRecord(105, "CodeReadNotHave", 0, 1, 4, "別のAimeで印刷したでらっくすパス", "", "おまけ効果として、\nレーティング対象楽曲が見れるようになるよ\n", "", -1, ""),
			new WindowMessageTableRecord(106, "SimpleSettingFirst", 0, 1, 2, "试着拍一张头像吧！", "", "", "", -1, "UI_CWD_FirstInfo_008"),
			new WindowMessageTableRecord(107, "SinmpeSettingNewFrame", 0, 1, 4, "追加了限时提供的相框！", "", "使用用新相框来制作一张纪念头像照吧！", "", -1, ""),
			new WindowMessageTableRecord(108, "MapSelectFirst", 0, 1, 2, "选择区域吧！", "", "", "", -1, "UI_CWD_FirstInfo_010"),
			new WindowMessageTableRecord(109, "CharaSelectFirst", 0, 1, 2, "进行旅行伙伴编成！", "", "", "", -1, "UI_CWD_FirstInfo_011"),
			new WindowMessageTableRecord(110, "CharaSelectGoodBad", 0, 1, 2, "选择符合该区域的旅行伙伴", "", "", "", -1, "UI_CWD_FirstInfo_012"),
			new WindowMessageTableRecord(111, "CategorySelectFirst", 0, 1, 2, "选择乐曲种类吧", "", "", "", -1, "UI_CWD_FirstInfo_014"),
			new WindowMessageTableRecord(112, "MusicSelectFirst", 0, 1, 2, "选择乐曲吧", "", "", "", -1, "UI_CWD_FirstInfo_015"),
			new WindowMessageTableRecord(113, "PlayReadyFirst", 0, 1, 2, "来进行游玩乐曲前的准备吧", "", "", "", -1, "UI_CWD_FirstInfo_016"),
			new WindowMessageTableRecord(114, "DxStandardFirst", 0, 1, 2, "DX/标准乐谱的切换", "", "", "", -1, "UI_CWD_FirstInfo_017"),
			new WindowMessageTableRecord(115, "OtomodachiFirst", 0, 1, 2, "尝试一下友人对战吧", "", "", "", -1, "UI_CWD_FirstInfo_038"),
			new WindowMessageTableRecord(116, "RateCategoryFirst", 0, 1, 3, "确认下评级对象乐曲", "", "这些都是会对你的DX评级有影响的乐曲哦\n试着找一下可以更新纪录的乐曲吧", "", -1, ""),
			new WindowMessageTableRecord(117, "CharaAwakeFirst", 0, 1, 3, "通过觉醒角色来获得收藏品吧！", "", "在每个旅行伙伴觉醒１次时都能获得头像！\n每个区域的总游戏数也会触发奖赏哟", "", -1, ""),
			new WindowMessageTableRecord(118, "TotalResultFirst", 0, 1, 2, "确认一下游戏成绩吧", "", "", "", -1, "UI_CWD_FirstInfo_021"),
			new WindowMessageTableRecord(119, "CollectionCustomFirst", 0, 1, 3, "来设置收藏品吧！", "", "设置后的收藏品会显示在画面上方哟\n获得新的收藏品后记得要去确认一下哦", "", -1, ""),
			new WindowMessageTableRecord(120, "DxPassFirst", 0, 1, 2, "でらっくすパスを印刷してみよう！", "", "", "", -1, "UI_CWD_FirstInfo_023"),
			new WindowMessageTableRecord(121, "FreedomFirst", 0, 1, 0, "フリーダムモードのルール", "", "<align=\"left\">・となりの画面に制限時間を表示しています\n・カテゴリセレクト～楽曲リザルトの間でカウントします\n・楽曲プレイ中、3・4・5・6番ボタンを長押し\n\u3000することで楽曲プレイ開始時に戻ります\n・Aimeをかざし、となりの画面で操作することで\n\u3000制限時間をゼロにして強制終了することができます", "", -1, ""),
			new WindowMessageTableRecord(122, "SortFirst", 0, 1, 3, "ソート設定の有効箇所", "", "ここで設定できるカテゴリにのみ\nソート設定が反映されます", "", -1, ""),
			new WindowMessageTableRecord(123, "AimeUseNotice", 0, 1, 2, "试着用微信号来玩吧", "", "", "", -1, "UI_CWD_FirstInfo_026"),
			new WindowMessageTableRecord(124, "MusicSelectCanceRecruit", 0, 1, 4, "已取消招募", "", "请重新选择想要玩的乐曲", "", 2000, ""),
			new WindowMessageTableRecord(125, "MusicSelectCancelConfirmHost", 0, 1, 4, "返回乐曲选择", "", "取消店内招募，可以吗？", "", -1, ""),
			new WindowMessageTableRecord(126, "MusicSelectCancelConfirmClient", 0, 1, 4, "返回乐曲选择", "", " 不参加店内招募，可以吗？", "", -1, ""),
			new WindowMessageTableRecord(127, "MusicSelectConfirmTrackStart", 0, 2, 4, "有玩家正在准备中", "", "现在就开始游戏可以吗？", "", -1, ""),
			new WindowMessageTableRecord(128, "MusicSelectForceTrackStart", 0, 2, 4, "乐曲开始", "", "招募到的玩家已经开始游戏了", "", 2000, ""),
			new WindowMessageTableRecord(129, "MusicSelectWaitToHost", 0, 2, 4, "有招募到的玩家正在等待", "", "请在招募到的玩家操作结束前耐心等待", "", -1, ""),
			new WindowMessageTableRecord(130, "PhotoAgree", 0, 1, 3, "关于纪念照片", "", "游戏结束时拍摄的照片可在事后进行确认和上传\n要拍摄纪念照片吗？", "", -1, ""),
			new WindowMessageTableRecord(131, "NetworkErrorUpPlaylog", 1, 1, 4, "网络连接错误", "", "网络连接发生错误\n无法保存后续游戏数据", "", 5000, ""),
			new WindowMessageTableRecord(132, "NetworkError", 1, 1, 4, "网络连接错误", "", "与服务器的连接已断开", "", -1, ""),
			new WindowMessageTableRecord(133, "EntryError", 1, 1, 4, "", "", "因为游戏点数不足无法参加游戏", "", -1, ""),
			new WindowMessageTableRecord(134, "MapCounterStop", 0, 1, 4, "", "", "恭喜通关！\n敬请期待新的地图！", "", -1, ""),
			new WindowMessageTableRecord(135, "BossAppearFirst", 0, 1, 2, "BOSS友人登场！", "", "", "", -1, "UI_CWD_FirstInfo_034"),
			new WindowMessageTableRecord(136, "BossStayHint", 0, 1, 2, "如何提升阶级？", "", "", "", -1, "UI_CWD_FirstInfo_033"),
			new WindowMessageTableRecord(137, "TrackSkip3Second", 1, 1, 3, "注意！", "", "中途强制结束！！\n3秒后，将会强制结束游玩", "", -1, ""),
			new WindowMessageTableRecord(138, "TrackSkip2Second", 1, 1, 3, "注意！", "", "中途强制结束！！\n2秒后，将会强制结束游玩", "", -1, ""),
			new WindowMessageTableRecord(139, "TrackSkip1Second", 1, 1, 3, "注意！", "", "中途强制结束！！\n1秒后，将会强制结束游玩", "", -1, ""),
			new WindowMessageTableRecord(140, "CharaLockInfo", 0, 1, 2, "通知信息", "", "", "", -1, "UI_CWD_FirstInfo_030"),
			new WindowMessageTableRecord(141, "LoginBonusFirst01", 0, 1, 2, "新しく「パートナー」が追加！", "", "", "", -1, "UI_CWD_FirstInfo_027"),
			new WindowMessageTableRecord(142, "LoginBonusFirst02", 0, 1, 2, "パートナーがナビゲーションするよ！", "", "", "", -1, "UI_CWD_FirstInfo_029"),
			new WindowMessageTableRecord(143, "LoginBonusFirst03", 0, 1, 2, "选择集章卡来收集印章吧", "", "", "", -1, "UI_CWD_FirstInfo_028"),
			new WindowMessageTableRecord(144, "CollectionPartnerFIrst", 0, 1, 4, "通知信息", "", "可以选择新的搭档哟！", "", -1, ""),
			new WindowMessageTableRecord(145, "TransferDx01", 0, 1, 0, "将继承以下信息", "", "<align=\"center\">分数\r\n歌曲/谱面的解禁情况\r\n区域的物品获得情况\r\n收藏品\r\n选项设置（仅限速度设置）</align>", "", -1, ""),
			new WindowMessageTableRecord(146, "TransferDx02", 0, 1, 0, "关于评级/段位的更新", "", "各乐曲的评级值虽然会被继承\r\n评级值会发生很大的变化\r\n阶级・段位将根据前版本的结果重新设定。", "", -1, ""),
			new WindowMessageTableRecord(147, "TransferDx03", 1, 1, 0, "网络连接错误", "", "数据通信失败了\r\n开启游客模式进行游戏", "", -1, ""),
			new WindowMessageTableRecord(148, "PassportCamera", 0, 1, 2, "INFORMATION", "", "", "", -1, "UI_CWD_FirstInfo_031"),
			new WindowMessageTableRecord(149, "CharaSelectCut", 0, 1, 2, "つあーメンバー編成の切り替えをしよう！", "", "", "", -1, "UI_CWD_FirstInfo_032"),
			new WindowMessageTableRecord(150, "SpecialBossAppear", 0, 1, 2, "打倒BOSS并获得传导乐曲！", "", "", "", -1, "UI_CWD_FirstInfo_035"),
			new WindowMessageTableRecord(151, "PhotoShootCancel", 0, 1, 4, "", "", "要取消拍摄头像吗？", "", -1, ""),
			new WindowMessageTableRecord(152, "FBRFirst", 0, 1, 2, "打倒友人，来积累阶级点数吧！", "", "", "", -1, "UI_CWD_FirstInfo_038"),
			new WindowMessageTableRecord(153, "FBRClassPoint", 0, 1, 2, "关于阶级点数", "", "", "", -1, "UI_CWD_FirstInfo_039"),
			new WindowMessageTableRecord(154, "FBRLegend", 0, 1, 2, "到达「LEGEND」阶级！", "", "", "", -1, "UI_CWD_FirstInfo_040"),
			new WindowMessageTableRecord(155, "TicketSelectFirst", 0, 1, 2, "功能票登场！", "", "", "", -1, "UI_CWD_FirstInfo_036"),
			new WindowMessageTableRecord(156, "ModeSelectSinRankAdd", 0, 1, 2, "来挑战试试吧！", "", "", "", -1, "UI_CWD_FirstInfo_037"),
			new WindowMessageTableRecord(157, "ModeSelectFirst", 0, 1, 2, "拍摄在这里哦！", "", "", "", -1, "UI_CWD_FirstInfo_041"),
			new WindowMessageTableRecord(158, "TicketConnectServer", 0, 1, 4, "", "", "正在购买功能票中", "", -1, ""),
			new WindowMessageTableRecord(159, "TicketConnectFailed", 1, 1, 3, "", "", "功能票购买失败\n将不使用功能票直接开始游戏", "", -1, ""),
			new WindowMessageTableRecord(160, "ModeSelectWhichOneTimeOut", 1, 1, 3, "", "", "未在时间内进入游戏\n将直接取消申请", "", -1, ""),
			new WindowMessageTableRecord(161, "EntryNoticeDataMigration", 0, 1, 0, "通知信息", "", "这之后将会返回申请界面", "", -1, ""),
			new WindowMessageTableRecord(162, "PlayRulesMessage", 0, 1, 5, "舞萌DX 游玩条款", "", "<align=\"center\">选择「是」后,\r\n将默认为同意了下记二维码的游玩条约。\r\nhttp://wc.wahlap.net/terms/\r\n</align>", "", -1, "UI_CWD_FirstInfo_BAN_QRcode"),
			new WindowMessageTableRecord(163, "BanWarning", 1, 1, 3, "通知信息", "", "当前账号存在违反我司游玩条款的嫌疑\n若今后再次发现类似情况\n将无法使用此账户登录游戏", "", -1, ""),
			new WindowMessageTableRecord(164, "BanExecution", 1, 1, 3, "通知信息", "", "当前账号因存在违反我司游玩条款的数据而无法使用。", "", -1, ""),
			new WindowMessageTableRecord(165, "SeasonStartPointGet", 0, 1, 2, "通知信息", "", "", "", -1, "UI_CWD_FirstInfo_042"),
			new WindowMessageTableRecord(166, "QuickRetry2Second", 1, 1, 3, "", "", "正在返回歌曲开头！！\n2秒后会结束游玩", "", -1, ""),
			new WindowMessageTableRecord(167, "QuickRetry1Second", 1, 1, 3, "", "", "正在返回歌曲开头！！\n1秒后会结束游玩", "", -1, ""),
			new WindowMessageTableRecord(168, "SelectionMusicFirst", 0, 1, 3, "追加新分类！", "", "从适合你的歌曲来推荐\r\n「根据你的选曲倾向」分类登场！\r\n也许会找到你还没听过的神曲哦。", "", -1, ""),
			new WindowMessageTableRecord(169, "RateMusicFirst", 0, 1, 3, "追加新分类！", "", "从评级相近的玩家的擅长曲来推荐\r\n「根据你的实力」分类登场！\r\n来挑战更高的目标吧！", "", -1, ""),
			new WindowMessageTableRecord(170, "InfinityRegionFirst", 0, 1, 3, "通知信息", "", "这个区域是无限区域\r\n先尝试走完其他区域吧！", "", -1, ""),
			new WindowMessageTableRecord(171, "UnlockUtage", 0, 1, 3, "添加宴会场分类！", "", "各种疯狂的谱面集结在这里！让我们一起热闹起来吧！\r\n※不会影响DX评分和全曲目总分。", "", -1, ""),
			new WindowMessageTableRecord(172, "PhotoShootSelect", 0, 1, 3, "拍摄头像", "", "拍摄照片并设为头像。\r\n让我们自定义顶部屏幕的个人资料吧！\r\n要进行头像拍摄吗？", "", -1, ""),
			new WindowMessageTableRecord(173, "LegendSeasonAppear", 0, 1, 2, "等待头目友人的出现吧！", "", "", "", -1, "UI_CWD_FirstInfo_043"),
			new WindowMessageTableRecord(174, "BuyItem", 0, 1, 4, "", "", "已交换物品！", "", -1, ""),
			new WindowMessageTableRecord(175, "Mission", 0, 1, 2, "每周任务请从这里开始！", "", "", "", -1, "UI_CWD_FirstInfo_044"),
			new WindowMessageTableRecord(176, "GetMileFirst", 0, 1, 3, "收集舞里程的方法", "", "完成任务来收集舞里程！\r\n在朋友登录时也可以获得奖励哦！", "", -1, ""),
			new WindowMessageTableRecord(177, "AddFavoriteMusic", 0, 1, 3, "", "", "已添加到我的收藏！", "", 500, ""),
			new WindowMessageTableRecord(178, "KaleidxScopeConfirm", 0, 1, 3, "", "", "这是挑战特殊关卡的高手模式。\r\n确定要开始万花筒模式吗？", "", -1, ""),
			new WindowMessageTableRecord(179, "GetKaleidxScopePrism", 0, 2, 3, "", "", "获得了碎片", "", -1, ""),
			new WindowMessageTableRecord(180, "KaleidxScopeConfirm2P", 0, 1, 3, "", "", "这是挑战特殊关卡的高手模式。\r\n确定要开始万花筒模式吗？\r\n\r\n如果参加后没有可玩的关卡，\r\n将切换到普通模式", "", -1, ""),
			new WindowMessageTableRecord(181, "KaleidxScopeToNormal", 0, 1, 3, "", "", "切换到普通模式", "", -1, "")
		};

		public static bool IsActive(this WindowMessageID self)
		{
			if (self >= WindowMessageID.EntryConfirmGuest && self < WindowMessageID.End)
			{
				return self != WindowMessageID.EntryConfirmGuest;
			}
			return false;
		}

		public static bool IsValid(this WindowMessageID self)
		{
			if (self >= WindowMessageID.EntryConfirmGuest)
			{
				return self < WindowMessageID.End;
			}
			return false;
		}

		public static void Clamp(this WindowMessageID self)
		{
			if (self < WindowMessageID.EntryConfirmGuest)
			{
				self = WindowMessageID.EntryConfirmGuest;
			}
			else if ((int)self >= GetEnd())
			{
				self = (WindowMessageID)GetEnd();
			}
		}

		public static int GetEnd(this WindowMessageID self)
		{
			return GetEnd();
		}

		public static WindowMessageID FindID(string enumName)
		{
			for (WindowMessageID windowMessageID = WindowMessageID.EntryConfirmGuest; windowMessageID < WindowMessageID.End; windowMessageID++)
			{
				if (windowMessageID.GetEnumName() == enumName)
				{
					return windowMessageID;
				}
			}
			return WindowMessageID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static WindowKindID GetKind(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Kind;
			}
			return WindowKindID.Invalid;
		}

		public static WindowPositionID GetPosition(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Position;
			}
			return WindowPositionID.Invalid;
		}

		public static WindowSizeID GetSize(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Size;
			}
			return WindowSizeID.Invalid;
		}

		public static string GetTitle(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Title;
			}
			return "";
		}

		public static string GetTitleEx(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].TitleEx;
			}
			return "";
		}

		public static string GetName(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static int GetLifetime(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Lifetime;
			}
			return 0;
		}

		public static string GetFileName(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FileName;
			}
			return "";
		}
	}
}
