namespace DB
{
	public static class CommonMessageIDEnum
	{
		private static readonly CommonMessageTableRecord[] records = new CommonMessageTableRecord[315]
		{
			new CommonMessageTableRecord(0, "Reset", "上画面情報すべてをリセットし、非表示にする", ""),
			new CommonMessageTableRecord(1, "Music_SetActive", "楽曲情報の表示設定", ""),
			new CommonMessageTableRecord(2, "Music_SetData", "楽曲情報の設定", ""),
			new CommonMessageTableRecord(3, "Music_SetGameData", "ゲームスコアを設定する", ""),
			new CommonMessageTableRecord(4, "User_SetActive", "ユーザー情報の表示設定", ""),
			new CommonMessageTableRecord(5, "User_SetData", "ユーザー情報を設定する", ""),
			new CommonMessageTableRecord(6, "User_SetTeamData", "ユーザーチーム情報の設定", ""),
			new CommonMessageTableRecord(7, "Chara_SetActive", "キャラクターセットの表示設定", ""),
			new CommonMessageTableRecord(8, "Chara_SetSlot", "キャラクターセットのスロットに情報を設定する", ""),
			new CommonMessageTableRecord(9, "Chara_SetTeamSlot", "キャラクターセットのチームスロットに情報を設定する", ""),
			new CommonMessageTableRecord(10, "Track_SetActive", "トラック数表示設定", ""),
			new CommonMessageTableRecord(11, "Track_SetTrackNum", "トラック数の情報を設定する", ""),
			new CommonMessageTableRecord(12, "Classic_SET", "クラシックモードの表示設定", ""),
			new CommonMessageTableRecord(13, "GameMode_Set", "ゲームモード開始終了の通知", ""),
			new CommonMessageTableRecord(14, "CreditMain", "クレジット情報をメインモニターに表示", ""),
			new CommonMessageTableRecord(15, "CreditSub", "クレジット情報をサブモニターに表示", ""),
			new CommonMessageTableRecord(16, "ReplaceUserIcon", "ユーザーアイコンを適応する", ""),
			new CommonMessageTableRecord(17, "Entry_InfoAime", "请扫描微信二维码进行游戏", ""),
			new CommonMessageTableRecord(18, "Entry_InfoCoin", "请投币", ""),
			new CommonMessageTableRecord(19, "Entry_InfoButton", "请按按键", ""),
			new CommonMessageTableRecord(20, "Entry_InfoNotes", "请在游戏画面上操作", ""),
			new CommonMessageTableRecord(21, "Entry_InfoMoreCoin", "请继续投币", ""),
			new CommonMessageTableRecord(22, "Entry_OnePlayer", "开始单人模式", ""),
			new CommonMessageTableRecord(23, "Entry_TwoPlayer", "开始双人模式", ""),
			new CommonMessageTableRecord(24, "Entry_Freedom", "开始自由模式", ""),
			new CommonMessageTableRecord(25, "Entry_TimeSkip", "长按跳过倒计时键结束报名", ""),
			new CommonMessageTableRecord(26, "Tutorial_Long_Intro_01", "你～好～我是“迪拉熊”\n我来说明舞萌的游戏操作哦♪", ""),
			new CommonMessageTableRecord(27, "Turotial_Tap_01", "首先是<size=30><color=#FF5668FF>TAP(点击)音符！</color></size>", ""),
			new CommonMessageTableRecord(28, "Turotial_Tap_02", "与判定线重合时要\n<size=30><color=#FF5668FF>轻拍按键或屏幕</color></size>！", ""),
			new CommonMessageTableRecord(29, "Turotial_Tap_03", "有各种各样的TAP(点击)音符呢…", ""),
			new CommonMessageTableRecord(30, "Turotial_Tap_04", "只要看准时机全都拍到就行啦！", ""),
			new CommonMessageTableRecord(31, "Tutorial_LetsPlay", "<size=30>试试看吧～！</size>", ""),
			new CommonMessageTableRecord(32, "Turotial_Each_01", "对了对了，\n有时会同时出现２个音符呢", ""),
			new CommonMessageTableRecord(33, "Turotial_Each_02", "这时可以试着用双手\n同时拍击它们哟！", ""),
			new CommonMessageTableRecord(34, "Turotial_Hold_01", "接下来是<size=30><color=#FF5668FF>HOLD(长按)音符！</color></size>", ""),
			new CommonMessageTableRecord(35, "Turotial_Hold_02", "当这个又细又长的音符同判定线重合开始，\n<color=#FF5668FF><size=30>就要一直按着</color></size>，直到它消失为止！\n", ""),
			new CommonMessageTableRecord(36, "Turotial_Slide_01", "接下来是<size=30><color=#FF5668FF>SLIDE(滑动)音符！</color></size>", ""),
			new CommonMessageTableRecord(37, "Turotial_Slide_02", "轻拍操作\n<size=30><color=#FF5668FF>和TAP(点击)音符是一样的</color></size>哟", ""),
			new CommonMessageTableRecord(38, "Turotial_Slide_03", "等待一拍后跟随\n<size=30><color=blue>☆</color><color=#FF5668FF>的移动轨迹在屏幕上滑动</color></size>！", ""),
			new CommonMessageTableRecord(39, "Turotial_Slide_04", "记得要先拍击<size=30><color=blue>☆</color><color=#FF5668FF>后再滑动</color></size>哦♪", ""),
			new CommonMessageTableRecord(40, "Turotial_TouchTap_01", "接着是<size=30><color=#FF5668FF>TOUCH(触摸)音符！</color></size>", ""),
			new CommonMessageTableRecord(41, "Turotial_TouchTap_02", "在快门闭合的瞬间\n<size=30><color=#FF5668FF>触摸屏幕！</color></size>", ""),
			new CommonMessageTableRecord(42, "Turotial_TouchHold_01", "最后！\n<size=30><color=#FF5668FF>TOUCH HOLD(长按触摸)音符！</color></size>", ""),
			new CommonMessageTableRecord(43, "Turotial_TouchHold_02", "在音符<size=30><color=#FF5668FF>消失前</color>\n<color=#FF5668FF>要一直按住不放</color></size>哦！", ""),
			new CommonMessageTableRecord(44, "Tutorial_End_01", "音符的说明就到这里！\n<size=30>辛苦啦♪</size>", ""),
			new CommonMessageTableRecord(45, "Tutorial_End_02", "那么，接下来就以通关为目标加油吧！\n<size=30>一路顺风♪</size>", ""),
			new CommonMessageTableRecord(46, "Tutorial_Short_Intro_01", "你～好～我是“迪拉熊”\n我来告诉你舞萌的新游戏要素哦♪", ""),
			new CommonMessageTableRecord(47, "Tutorial_Ex_01", "<size=30><color=#FF5668FF>增加了EX音符！</color></size>\n可以让GOOD(良好)判定也变成“完美”哦♪", ""),
			new CommonMessageTableRecord(48, "Tutorial_NewHold_02", "<size=26><color=#FF5668FF>音符结束后一直按着也是没关系</color></size>哒！\n即便中途松开也可以重新按♪", ""),
			new CommonMessageTableRecord(49, "NewUserName", "欢迎！", ""),
			new CommonMessageTableRecord(50, "GuestUserName", "游客", ""),
			new CommonMessageTableRecord(51, "DefaultUserName", "ｍａｉｍａｉ", ""),
			new CommonMessageTableRecord(52, "Scroll_Map_Select", "请选择要前往的区域   各区域都有独特的旅行伙伴、收藏品以及乐曲！试着来收集吧！", ""),
			new CommonMessageTableRecord(53, "Scroll_Character_Select", "选择组队的旅行伙伴   同“擅长”水准的旅行伙伴组队容易走得更远哦", ""),
			new CommonMessageTableRecord(54, "Scroll_Category_Select", "请选择想要搜索的乐曲种类\u3000\u3000\u3000↑上方的乐曲也包含在内哟\u3000\u3000\u3000通过按<color=#51bcf3><sprite name=left_arrow_w></color> <color=#ff4100><sprite name=right_arrow_w></color>键可以更改种类・排序的设置哟", ""),
			new CommonMessageTableRecord(55, "Scroll_Music_Select", "请选择想要游玩的乐曲\u3000\u3000\u3000通过按<color=#51bcf3><sprite name=left_arrow_w></color> <color=#ff4100><sprite name=right_arrow_w></color>键可以更改种类･排序的设置哟\u3000\u3000\u3000同时按下左右偏上位置的按钮的话就可以在“DX乐谱”和“标准乐谱”之间切换哦", ""),
			new CommonMessageTableRecord(56, "Scroll_Category_Sort_Setting", "试着按照想搜索的乐曲来设定下种类和排序吧", ""),
			new CommonMessageTableRecord(57, "Scroll_Level_Select_Normal", "请选择难度   想更换乐曲时，按返回键就可以哦", ""),
			new CommonMessageTableRecord(58, "Scroll_Level_Select_Otomodachi", "请选择难度   选择比友人对战的对手更低的难度时，将无法进行友人对战哦", ""),
			new CommonMessageTableRecord(59, "Scroll_Play_Setting", "选项设定好了吗？   耳机音量也可以调整哦   都准备好的话按下“乐曲开始”按键吧", ""),
			new CommonMessageTableRecord(60, "Scroll_Option", "首先确认速度！   可以边看演示边设定各种选项", ""),
			new CommonMessageTableRecord(61, "Scroll_Collection_Top", "请选择想要设置的收藏品   本次新获得的收藏品上会标有“新”哟", ""),
			new CommonMessageTableRecord(62, "Scroll_Collection_Icon", "请选择想要设置的头像   设置后可以在上方画面进行确认！", ""),
			new CommonMessageTableRecord(63, "Scroll_Collection_Nameplate", "请选择想要设置的姓名框   设置后可以在上方画面进行确认！", ""),
			new CommonMessageTableRecord(64, "Scroll_Collection_Title", "请选择想要设置的称号   设置后可以在上方画面进行确认！", ""),
			new CommonMessageTableRecord(65, "Scroll_Collection_Partner", "请选择喜欢的搭档", ""),
			new CommonMessageTableRecord(66, "Scroll_Collection_Frame", "请选择想替换的背景！\u3000更换后记得在上方屏幕确认哟！", ""),
			new CommonMessageTableRecord(67, "UnderServerMaintenance", "因系统维护，无法进行游戏", ""),
			new CommonMessageTableRecord(68, "AimeOffline", "网络不佳，目前无法进行会员登陆\n只能通过游客模式参加游戏", ""),
			new CommonMessageTableRecord(69, "MapSelect_DecisionSerif", "就这么决定喽", ""),
			new CommonMessageTableRecord(70, "MapSelect_CloseMap", "走完[ちほー名]\r\n就能前往这里了哟！", ""),
			new CommonMessageTableRecord(71, "MapSelect_CloseReplaceName", "[ちほー名]", ""),
			new CommonMessageTableRecord(72, "MapSelect_UnknownMapName", "？？？？区域", ""),
			new CommonMessageTableRecord(73, "MapSelect_To", "  まで", ""),
			new CommonMessageTableRecord(74, "MusicSelectConnectNG_Freedom", "フリーダムモードのため\n店内マッチングはできません", ""),
			new CommonMessageTableRecord(75, "MusicSelectConnectNG_Ghost", "友人对战乐曲\n无法进行店内招募", ""),
			new CommonMessageTableRecord(76, "MusicSelectConnectNG_Single", "根据该乐曲设置\r\n无法进行店内招募", ""),
			new CommonMessageTableRecord(77, "MusicSelectVsUpperDifficulty", "这个难度对你来说有点难哦", ""),
			new CommonMessageTableRecord(78, "MusicSelectVsLowerDifficulty", "这个难度对你来说太简单，无法体现你的技术水准", ""),
			new CommonMessageTableRecord(79, "CodeReadBoostDate", "ブースト期限", ""),
			new CommonMessageTableRecord(80, "CodeReadBoostDateAt", "まで", ""),
			new CommonMessageTableRecord(81, "CodeReadBoostOutOfDate", "このカードは期限外です", ""),
			new CommonMessageTableRecord(82, "CodeReadNotUsed", "このカードは使用できません", ""),
			new CommonMessageTableRecord(83, "CodeReadThisCardUse", "このカードを使用しますか？", ""),
			new CommonMessageTableRecord(84, "CodeReadPromoCodeUnmatch", "プロモーションコードが一致しません", ""),
			new CommonMessageTableRecord(85, "CodeReadNotBuy", "このカードは購入されていません", ""),
			new CommonMessageTableRecord(86, "CodeReadAllreadyRelease", "すでに解放されています", ""),
			new CommonMessageTableRecord(87, "ResultKumaMessage01", "恭喜通关！", ""),
			new CommonMessageTableRecord(88, "ResultKumaMessage02", "真厉害啊！", ""),
			new CommonMessageTableRecord(89, "ResultKumaMessage03", "太棒啦！", ""),
			new CommonMessageTableRecord(90, "ResultKumaMessage04", "恭喜你♪", ""),
			new CommonMessageTableRecord(91, "ResultKumaMessage05", "干得不错哦♪", ""),
			new CommonMessageTableRecord(92, "CollectionNum", "获得数", ""),
			new CommonMessageTableRecord(93, "CollectionTotalNum", "总获得数", ""),
			new CommonMessageTableRecord(94, "Entry_OldSrvDisconnect", "現在、Aimeの新規作成と引き継ぎはできません", ""),
			new CommonMessageTableRecord(95, "MusicSelectGhostPlayTime", "游戏日期", ""),
			new CommonMessageTableRecord(96, "MusicSelectGhostPllayDefaultTime", "----/--/-- --:--", ""),
			new CommonMessageTableRecord(97, "MusicSelectGhostInfo", "和全国的玩家对战", ""),
			new CommonMessageTableRecord(98, "MusicSelectOptionMenuSpeed", "拍击速度：", ""),
			new CommonMessageTableRecord(99, "MusicSelectOptionMenuMirror", "镜像模式：", ""),
			new CommonMessageTableRecord(100, "MusicSelectOptionMenuTrackSkip", "跳过乐曲：", ""),
			new CommonMessageTableRecord(101, "CommonCredits", "可用点数  ", ""),
			new CommonMessageTableRecord(102, "CommonFreePlay", "免费试玩", ""),
			new CommonMessageTableRecord(103, "SystemGood", "好", ""),
			new CommonMessageTableRecord(104, "SystemBad", "坏", ""),
			new CommonMessageTableRecord(105, "SystemCheck", "正在检查", ""),
			new CommonMessageTableRecord(106, "SystemNa", "无", ""),
			new CommonMessageTableRecord(107, "SystemWarn", "警告", ""),
			new CommonMessageTableRecord(108, "SystemDupli", "(DUPLI)", ""),
			new CommonMessageTableRecord(109, "PlInfomationLeft", "不要拍得太用力哦", ""),
			new CommonMessageTableRecord(110, "PlInfomationRight", "不要滑得太用力哦", ""),
			new CommonMessageTableRecord(111, "GetWindowMusic", "获得了新的乐曲哟！", ""),
			new CommonMessageTableRecord(112, "GetWindowMusicUnlock", "解禁该乐曲了哟！", ""),
			new CommonMessageTableRecord(113, "GetWindowMusicTrans", "乐曲传送！可以在自己的账号上游玩了哟！", ""),
			new CommonMessageTableRecord(114, "GetWindowChara", "出现了新成员！", ""),
			new CommonMessageTableRecord(115, "GetWindowGhost", "※过了限定时间后便会消失", ""),
			new CommonMessageTableRecord(116, "GetWindowGhostTitle", "一同游玩的话可加快区域中的移动哟！", ""),
			new CommonMessageTableRecord(117, "GetWindowIsland", "好像可以到新的区域啊！等一下去看看吧！", ""),
			new CommonMessageTableRecord(118, "GetWindowCollection", "获得了新的收藏品！", ""),
			new CommonMessageTableRecord(119, "CharaSetNormal", "请触摸想要转换的成员", ""),
			new CommonMessageTableRecord(120, "CharaSetNewCommer", "触摸一下可设置新成员哦", ""),
			new CommonMessageTableRecord(121, "Entry_QRMessage", "2次元バーコードから\nAimeサービスサイトに登録を行ってください\n", ""),
			new CommonMessageTableRecord(122, "Entry_AccessCodeMessage", "2次元バーコードから\nAimeサービスサイトに登録を行ってください", ""),
			new CommonMessageTableRecord(123, "Entry_AccessCodeMessage1", "2次元バーコードは他人に使われないようにご注意ください\n", ""),
			new CommonMessageTableRecord(124, "ErrorIDTitle", "1.错误所属编号", ""),
			new CommonMessageTableRecord(125, "ErrorMessageTitle", "2.错误的名称", ""),
			new CommonMessageTableRecord(126, "ErrorDateTitle", "3.发生错误的日期和时间", ""),
			new CommonMessageTableRecord(127, "MusicSelectEnableMatch", "开始招募！", ""),
			new CommonMessageTableRecord(128, "MusicSelectDisableMatch", "根据该乐曲设置\r\n无法进行店内招募", ""),
			new CommonMessageTableRecord(129, "MusicSelectMatchEntry", "正在招募玩家", ""),
			new CommonMessageTableRecord(130, "MusicSelectMatchSetup", "正在准备中", ""),
			new CommonMessageTableRecord(131, "MusicSelectMatchSet", "准备OK！", ""),
			new CommonMessageTableRecord(132, "MusicSelectOptionBasic", "初级推荐设置", ""),
			new CommonMessageTableRecord(133, "MusicSelectOptionAdvanced", "高级推荐设置", ""),
			new CommonMessageTableRecord(134, "MusicSelectOptionExpert", "专家推荐设置", ""),
			new CommonMessageTableRecord(135, "MusicSelectOptionCustom", "详细设置", ""),
			new CommonMessageTableRecord(136, "MusicSelectOptionBasicInfo", "推荐给选择\r\nBASIC(初级)的玩家", ""),
			new CommonMessageTableRecord(137, "MusicSelectOptionAdvancedInfo", "推荐给选择\r\nADVANCED(高级)的玩家", ""),
			new CommonMessageTableRecord(138, "MusicSelectOptionExpertInfo", "推荐给选择\r\nEXPERT(专家)的玩家", ""),
			new CommonMessageTableRecord(139, "MusicSelectOptionCustomInfo", "可于选项中作设置", ""),
			new CommonMessageTableRecord(140, "MusicSelectOptionVol", "请使用「＋键」和「ー键」作调整", ""),
			new CommonMessageTableRecord(141, "PhotoEditTouchZoom", "触摸屏幕可关掉扩大功能", ""),
			new CommonMessageTableRecord(142, "SimpleSettingStartThisData", "用此数据记录开始游戏", ""),
			new CommonMessageTableRecord(143, "SimpleSettingHeadphoneVol", "耳机音量设置", ""),
			new CommonMessageTableRecord(144, "SimpleSettingCheckPreview", "在预览画面中确认镜头的位置\r\n按下拍照键后3秒内就会自动拍照哦", ""),
			new CommonMessageTableRecord(145, "SimpleSettingCheckCamera", "摆好姿势，看向镜头！", ""),
			new CommonMessageTableRecord(146, "TutorialSelectNew", "第一次玩请按这里！", ""),
			new CommonMessageTableRecord(147, "TutorialSelectBasic", "玩过的人请按这里！", ""),
			new CommonMessageTableRecord(148, "LoginBonusInfo", "获得的搭档可以之后在收藏品页面进行设置哦！", ""),
			new CommonMessageTableRecord(149, "TournamentInfo_1", "在线预选赛开放中！！", ""),
			new CommonMessageTableRecord(150, "TournamentInfo_2", "地区大赛开放中！！", ""),
			new CommonMessageTableRecord(151, "TournamentInfo_3", "顶点决胜开放中！！", ""),
			new CommonMessageTableRecord(152, "ChallengeInfoAssignmentTitle", "出现课题曲！", ""),
			new CommonMessageTableRecord(153, "ChallengeInfoAssignmentMessage01", "挑战并获得课题曲！", ""),
			new CommonMessageTableRecord(154, "ChallengeInfoAssignmentMessage02", "如果不通关课题曲将无法继续前进", ""),
			new CommonMessageTableRecord(155, "ChallengeInfoPerfectTitle", "完美挑战曲出现", ""),
			new CommonMessageTableRecord(156, "ChallengeInfoPerfectMessage01", "挑战完美挑战曲并解禁吧！", ""),
			new CommonMessageTableRecord(157, "ChallengeInfoPerfectMessage02", "完美挑战曲会在游玩过程中根据事先设定好的生命值强制结束乐曲", ""),
			new CommonMessageTableRecord(158, "MapResultInfoChallenge01", "试着解禁完美挑战曲吧！", ""),
			new CommonMessageTableRecord(159, "MapResultInfoChallenge02", "离规则变简单还剩[残り]天", ""),
			new CommonMessageTableRecord(160, "MapResultInfoChallenge02Replace", "[残り]", ""),
			new CommonMessageTableRecord(161, "MapResultInfoStageFailed", "需要完走完美挑战曲才可以继续前进", ""),
			new CommonMessageTableRecord(162, "MapResultInfoTask01", "来通关课题曲吧！", ""),
			new CommonMessageTableRecord(163, "MapResultInfoTask02", "必须通关课题曲才能继续前进", ""),
			new CommonMessageTableRecord(164, "TransmissionMusic", "一起游玩传导乐曲并将乐曲传送给其他玩家吧！", ""),
			new CommonMessageTableRecord(165, "RegionalSelectCountMusic", "离下一首乐曲还剩", ""),
			new CommonMessageTableRecord(166, "RegionalSelectCountCollection", "离获得收藏品还剩", ""),
			new CommonMessageTableRecord(167, "RegionalSelectTotalDistancce", "区域累计距离", ""),
			new CommonMessageTableRecord(168, "RegionalSelectEvent", "活动开放中！", ""),
			new CommonMessageTableRecord(169, "ExtraInfoBoss", "和谱师们决胜吧！", ""),
			new CommonMessageTableRecord(170, "ExtraInfoSpecialBoss", "打倒头目并获得传导乐曲！", ""),
			new CommonMessageTableRecord(171, "GhostJumpText", "友人对战指定乐曲", ""),
			new CommonMessageTableRecord(172, "GhostReturnText", "返回通常选曲", ""),
			new CommonMessageTableRecord(173, "UnlockMusicTransmission", "乐曲传送！可以在自己的账号上游玩了哟！", ""),
			new CommonMessageTableRecord(174, "UnlockMusicScoreRanking", "获得比赛专用乐曲！", ""),
			new CommonMessageTableRecord(175, "UnlockMusicCollection", "获得乐曲！", ""),
			new CommonMessageTableRecord(176, "LoginBonusStmp", "1天可以集1个印章\r\n两人游玩的话便可以多获得1个哟！", ""),
			new CommonMessageTableRecord(177, "LoginBonusCharacterSelect", "请选择想要获得的报酬的[集章卡]！", ""),
			new CommonMessageTableRecord(178, "MusicSelectConnectNG_Challenge", "完美挑战曲无法进行店内联机", ""),
			new CommonMessageTableRecord(179, "MusicSelectConnectNG_Course", "段位认定模式下无法进行店内联机", ""),
			new CommonMessageTableRecord(180, "GetTicket", "获得了功能票", ""),
			new CommonMessageTableRecord(181, "SettingWindowDXPass", "ONにするとでらっくすパスの読み込みができます\nでらっくすパスはカードメイカーで購入できます", ""),
			new CommonMessageTableRecord(182, "SettingWindowIconPhoto", "可以拍摄头像", ""),
			new CommonMessageTableRecord(183, "SettingWindowMemberEdit", "开启（ON）时，可以自行设定旅行伙伴\r\n关闭（OFF）时，将会由系统自动设定", ""),
			new CommonMessageTableRecord(184, "SettingWindowPlayPhoto", "可以在乐曲游玩后拍摄纪念照", ""),
			new CommonMessageTableRecord(185, "SettingWindowNextTime", "下次游玩时变更", ""),
			new CommonMessageTableRecord(186, "SettingWindowHeadPhoneVolume", "可以通过「＋键」「ー键」来调整音量", ""),
			new CommonMessageTableRecord(187, "CourseDaniInfo", "<color=#FFFF><size=100%><sprite name=DNM></size></color> 生命值归0时也可以继续游玩，但是段位会判定为不合格", ""),
			new CommonMessageTableRecord(188, "CourceShinDaniInfo", "<color=#FFFF><size=100%><sprite name=DNM></size></color> 生命值归0时游戏将自动结束！", ""),
			new CommonMessageTableRecord(189, "CourseLeftLife", "剩余生命值", ""),
			new CommonMessageTableRecord(190, "PhotoShootMessage", "在预览画面中确认镜头的位置\r\n按下拍照键的3秒后就会自动拍照哦", ""),
			new CommonMessageTableRecord(191, "PhotoShootCountDown", "摆好姿势，看向镜头！", ""),
			new CommonMessageTableRecord(192, "CourseModeDani", "四曲通关并还有剩余生命值的\r\n话便可获得段位！", ""),
			new CommonMessageTableRecord(193, "CourseModeShinDani", "追求真正的舞萌力吧！", ""),
			new CommonMessageTableRecord(194, "CourseModeRandom", "运气也是实力的一部分！\r\n测试运气的段位认定！", ""),
			new CommonMessageTableRecord(195, "EntryTimeOutCredit", "返回标题界面\r\n还有剩余代币哟！", ""),
			new CommonMessageTableRecord(196, "EntryTimeOut", "返回标题界面", ""),
			new CommonMessageTableRecord(197, "ModeSelectDecide", "按下确定键继续", ""),
			new CommonMessageTableRecord(198, "ModeSelectEntryWait", "请稍等", ""),
			new CommonMessageTableRecord(199, "TicketMiniFree", "区域前进{0}倍票", ""),
			new CommonMessageTableRecord(200, "TicketMiniFreeConditions", "持有{0}张", ""),
			new CommonMessageTableRecord(201, "TicketMiniChara", "旅行伙伴等级提升{0}倍票", ""),
			new CommonMessageTableRecord(202, "TicketMiniEventConditions", "还剩{0}天", ""),
			new CommonMessageTableRecord(203, "TicketMiniPaid01", "区域前进{0}倍票", ""),
			new CommonMessageTableRecord(204, "TicketMiniPaid02", "区域前进3倍票", ""),
			new CommonMessageTableRecord(205, "TicketBigFree", "区域前进{0}倍票", ""),
			new CommonMessageTableRecord(206, "TicketBigFreeInfo", "可以提升移动距离和角色等级上升速度的票", ""),
			new CommonMessageTableRecord(207, "TicketBigFreeConditions", "最多可以持有5张票，多余的票将会被作废", ""),
			new CommonMessageTableRecord(208, "TicketBigEvent", "区域前进{0}倍票", ""),
			new CommonMessageTableRecord(209, "TicketBigEventInfo", "可以提升移动距离的票", ""),
			new CommonMessageTableRecord(210, "TicketBigLink", "特殊功能票", ""),
			new CommonMessageTableRecord(211, "TicketBigLinkConditions", "这张功能票的持有数量将在早上4点被重置", ""),
			new CommonMessageTableRecord(212, "TicketBigPaid01", "区域前进{0}倍票", ""),
			new CommonMessageTableRecord(213, "TicketBigPaid02", "区域前进3倍票", ""),
			new CommonMessageTableRecord(214, "TicketBigPaidInfo", "可以提升移动距离和角色等级上升速度的票", ""),
			new CommonMessageTableRecord(215, "CreditInsertCoin", "可用点数", ""),
			new CommonMessageTableRecord(216, "EventResultMessage", "长压 <color=#229AE1><sprite index=17></color> <color=#F32A1F><sprite index=20></color> 键来结束比赛成绩界面", ""),
			new CommonMessageTableRecord(217, "LoginBonusAskPartnerSet", "要立刻使用刚获得的搭档吗？", ""),
			new CommonMessageTableRecord(218, "LoginBonusPartnerSet", "已设置！", ""),
			new CommonMessageTableRecord(219, "LoginBonusCannotGetTicketMax", "持有的区域前进1.5倍票的张数已达上限\r\n无法再次购买", ""),
			new CommonMessageTableRecord(220, "LoginBonusReleaseNotesStandard", "解禁了标准谱面！", ""),
			new CommonMessageTableRecord(221, "LoginBonusReleaseNotesDelux", "解禁了DX谱面！", ""),
			new CommonMessageTableRecord(222, "FriendSeason", "季度", ""),
			new CommonMessageTableRecord(223, "FriendSeasonTotalSeasonPoint", "总计季度积分", ""),
			new CommonMessageTableRecord(224, "FriendSeasonSPToGet", "[数値]季度积分达成后获得奖励！", ""),
			new CommonMessageTableRecord(225, "FriendSeasonRankToGet", "[数値]位以内名次内可额外获得奖励！", ""),
			new CommonMessageTableRecord(226, "FriendSeasonReplaceNumber", "[数値]", ""),
			new CommonMessageTableRecord(227, "FriendSeasonRewardEarned", "积分奖励已获得！", ""),
			new CommonMessageTableRecord(228, "TicketCompensationForErrors", "因上次游玩中游戏异常结束\r\n发放补偿票", ""),
			new CommonMessageTableRecord(229, "RewardItemTypePartner", "搭档", ""),
			new CommonMessageTableRecord(230, "RewardItemTypeCharacter", "旅行伙伴", ""),
			new CommonMessageTableRecord(231, "RewardItemTypeIcon", "头像", ""),
			new CommonMessageTableRecord(232, "RewardItemTypePlate", "姓名框", ""),
			new CommonMessageTableRecord(233, "RewardItemTypeFrame", "背景", ""),
			new CommonMessageTableRecord(234, "RewardItemTypeTitle", "称号", ""),
			new CommonMessageTableRecord(235, "RewardItemTypeMusicNew", "乐曲", ""),
			new CommonMessageTableRecord(236, "ChallengeInfoAssignmentMessage03", " 来挑战课题曲吧！", ""),
			new CommonMessageTableRecord(237, "ChallengeInfoPerfectMessage03", "快来挑战完美挑战曲吧！", ""),
			new CommonMessageTableRecord(238, "TrialNGbyEventMode", "大会模式下\r\n无法进行邀请游玩", ""),
			new CommonMessageTableRecord(239, "TrialNGbyBothEntry", "双人模式下\r\n无法进行邀请游玩", ""),
			new CommonMessageTableRecord(240, "TrialNGbyGuestPlay", "游客模式下\r\n无法进行邀请游玩", ""),
			new CommonMessageTableRecord(241, "TrialNGbyGameMode", "当前模式\r\n无法进行邀请游玩", ""),
			new CommonMessageTableRecord(242, "TrialNGbyPlayedToday", "今日份的邀请游玩已用完\r\n无法再次使用", ""),
			new CommonMessageTableRecord(243, "LoginBonusScrollText", "集齐印章便可获得奖励哟！一天可以集一枚印章！", ""),
			new CommonMessageTableRecord(244, "TrialEnable", "有效", ""),
			new CommonMessageTableRecord(245, "TrialEnableBasic", "有效\r\n<size=79%>(BASIC 初级)</size>", ""),
			new CommonMessageTableRecord(246, "TrialEnableAdvanced", "有效\r\n<size=79%>(ADVANCED 高级)</size>", ""),
			new CommonMessageTableRecord(247, "TrialDisable", "无效", ""),
			new CommonMessageTableRecord(248, "TrialInfo", "邀请游玩有效", ""),
			new CommonMessageTableRecord(249, "TrialMessage01", "和好友们一起游玩吧！", ""),
			new CommonMessageTableRecord(250, "TrialMessage02", "首先尝试下通关乐曲吧♪", ""),
			new CommonMessageTableRecord(251, "Entry_FelicaSiteAndQR_Title", "Aimeサービスサイトへの登録", ""),
			new CommonMessageTableRecord(252, "Entry_FelicaSiteAndQR", "登録しておくと機種変更や紛失・故障などの\r\nトラブル時にデータを引き継ぐことができます\r\n\r\n2次元バーコードから\r\nAimeサービスサイトへの登録が行えます", ""),
			new CommonMessageTableRecord(253, "ScoreAttackRankingInfoScore", "现在的分数", ""),
			new CommonMessageTableRecord(254, "ScoreAttackRankingInfoRanking", "现在的排名：第", ""),
			new CommonMessageTableRecord(255, "ScoreAttackRankingInfoRank", "名", ""),
			new CommonMessageTableRecord(256, "ScoreAttackRuleInfo1", "同一局游戏内游玩的KOP对象乐曲的合计达成率将作为得分", ""),
			new CommonMessageTableRecord(257, "ScoreAttackRuleInfo2", "当选择<color=#c98cf6ff>大师</color>以外的难度时，乐曲的达成率将如下减少", ""),
			new CommonMessageTableRecord(258, "ScoreAttackRuleInfo3", "<color=#ff5a66ff>专家</color>… -1.0000%     <color=#f8df3aff>高级</color>… -2.0000%     <color=#81d955ff>基础</color>… -3.0000%", ""),
			new CommonMessageTableRecord(259, "GenreSelectForPopular", "这里是流行歌曲哟！", ""),
			new CommonMessageTableRecord(260, "GenreSelectForYouTwo", "从适合两个人的歌曲来推荐哟！", ""),
			new CommonMessageTableRecord(261, "GenreSelectForYou", "从适合你的歌曲来推荐哟！", ""),
			new CommonMessageTableRecord(262, "GenreSelectForRating", "从评级相近的玩家的擅长曲来推荐哟！", ""),
			new CommonMessageTableRecord(263, "GenreChainCardClearTracks", "♪通关曲数", ""),
			new CommonMessageTableRecord(264, "GenreChainCardTracks", "♪乐曲数", ""),
			new CommonMessageTableRecord(265, "TicketDiscardInfo", "如果已经持有5张票，新获得的票将会作废", ""),
			new CommonMessageTableRecord(266, "MusicPlayStatusAverage", "平均达成率", ""),
			new CommonMessageTableRecord(267, "MusicPlayStatusClear", "通关的曲数", ""),
			new CommonMessageTableRecord(268, "ModeSelectScrollText", "请选择想游玩的模式吧！", ""),
			new CommonMessageTableRecord(269, "RegionSelectScrollText", "请选择区域吧！", ""),
			new CommonMessageTableRecord(270, "TicketSelectScrollText", "请选择想使用的功能票吧！", ""),
			new CommonMessageTableRecord(271, "DaniTotalScore", "合计成绩", ""),
			new CommonMessageTableRecord(272, "DaniDeluxScore", "DX分数", ""),
			new CommonMessageTableRecord(273, "DaniMaxLevel", "等级上限 ", ""),
			new CommonMessageTableRecord(274, "ExtraInfoReliefLEGEND", "战胜谱面小子，获得特别的乐曲！", ""),
			new CommonMessageTableRecord(275, "TicketMiniPaid03", "每周区域前进{0}倍票", ""),
			new CommonMessageTableRecord(276, "TicketMiniPaid04", "区域前进5倍票", ""),
			new CommonMessageTableRecord(277, "TicketMiniPaid05", "区域前进6倍票", ""),
			new CommonMessageTableRecord(278, "TicketBigPaid03", "区域前进4倍票", ""),
			new CommonMessageTableRecord(279, "TicketBigPaid04", "区域前进5倍票", ""),
			new CommonMessageTableRecord(280, "TicketBigPaid05", "区域前进6倍票", ""),
			new CommonMessageTableRecord(281, "LoginBonusPreviewInfo", "收集印章即可获得此奖励！", ""),
			new CommonMessageTableRecord(282, "FriendBattleFirstInfoDendou", "获得胜利并获得传导乐曲！", ""),
			new CommonMessageTableRecord(283, "TicketBigInfo01", "区域前进距离", ""),
			new CommonMessageTableRecord(284, "TicketBigInfo02", "旅行伙伴升级", ""),
			new CommonMessageTableRecord(285, "TicketBigInfo03", "可游玩MASTER(大师)・Re:MASTER(宗师)难度", ""),
			new CommonMessageTableRecord(286, "UtageUnlockedInfo", "各种疯狂的谱面集结在这里！\r\n让我们一起热闹起来吧！\r\n※不会影响DX评分和\r\n全曲目总分", ""),
			new CommonMessageTableRecord(287, "UtageLockedInfo", "DX评分达到10000\r\n以上即可解锁！\r\n两人合计达到\r\n10000也可以！", ""),
			new CommonMessageTableRecord(288, "TrialNGbyUtage", "宴会场下无法进行\r\n邀请游玩", ""),
			new CommonMessageTableRecord(289, "MusicSelectConnectNG_Utage", "宴会场下无法进行店内招募", ""),
			new CommonMessageTableRecord(290, "Scroll_Level_Select_Utage", "请仔细阅读游戏说明后再开始哟！如果想要更换乐曲，请按返回按钮哟", ""),
			new CommonMessageTableRecord(291, "UtageOptionTitle", "锁定设置", ""),
			new CommonMessageTableRecord(292, "ExtraInfoLEGEND", "达到LEGEND(传奇)阶级即可获得传导乐曲！", ""),
			new CommonMessageTableRecord(293, "LoginBonusAskPartnerSet_SpeakJPN", "要立刻使用刚获得的搭档吗？\r\n<color=red><size=80%>这位搭档使用的是日语语音哦！</size></color>", ""),
			new CommonMessageTableRecord(294, "RegionalSelectNextReward", "距离下个奖励 还有", ""),
			new CommonMessageTableRecord(295, "TicketBigShopWeekly", "每周区域前进{0}倍票", ""),
			new CommonMessageTableRecord(296, "TicketBigShopWeeklyInfo", "可以提升移动距离的票", ""),
			new CommonMessageTableRecord(297, "TicketBigShopWeeklyConditions", "每周最多可以持有1张票", ""),
			new CommonMessageTableRecord(298, "TicketBigShopChara", "旅行伙伴等级提升{0}倍票", ""),
			new CommonMessageTableRecord(299, "TicketBigShopCharaInfo", "可以提升角色等级上升速度的票", ""),
			new CommonMessageTableRecord(300, "TicketBigShopCharaConditions", "最多可以持有5张票", ""),
			new CommonMessageTableRecord(301, "ShopNotEnoughMaiMaile", "舞里程不足", ""),
			new CommonMessageTableRecord(302, "ShopZeroItemStock", "没有库存", ""),
			new CommonMessageTableRecord(303, "ShopUserMaxStock", "持有数量已达上限", ""),
			new CommonMessageTableRecord(304, "ConfirmationOfGiftGiving", "要赠送{1}个礼物给\r\n{0}吗？", ""),
			new CommonMessageTableRecord(305, "Scroll_Collection_Shop", "请选择想要交换的物品！", ""),
			new CommonMessageTableRecord(306, "CollectionWindowTextCollection", "获得了新的收藏品！", ""),
			new CommonMessageTableRecord(307, "CollectionWindowTextStamp", "收集印章可以获得这个奖励哦！", ""),
			new CommonMessageTableRecord(308, "CollectionWindowTextItem", "获得了新物品！", ""),
			new CommonMessageTableRecord(309, "PartnerPresent", "礼物", ""),
			new CommonMessageTableRecord(310, "MusicSelectConnectNG_Kaleidx", "万花筒模式下\r\n无法进行店内匹配", ""),
			new CommonMessageTableRecord(311, "NotesDesignerTitle", "谱师", ""),
			new CommonMessageTableRecord(312, "CollectionPreview_Title", "是否设置当前选择的收藏品？", ""),
			new CommonMessageTableRecord(313, "CollectionPreview_Fukidashi", "上方屏幕可预览！", ""),
			new CommonMessageTableRecord(314, "TicketBigInfo04", "狂欢积分", "")
		};

		public static bool IsActive(this CommonMessageID self)
		{
			if (self >= CommonMessageID.Reset && self < CommonMessageID.End)
			{
				return self != CommonMessageID.Reset;
			}
			return false;
		}

		public static bool IsValid(this CommonMessageID self)
		{
			if (self >= CommonMessageID.Reset)
			{
				return self < CommonMessageID.End;
			}
			return false;
		}

		public static void Clamp(this CommonMessageID self)
		{
			if (self < CommonMessageID.Reset)
			{
				self = CommonMessageID.Reset;
			}
			else if ((int)self >= GetEnd())
			{
				self = (CommonMessageID)GetEnd();
			}
		}

		public static int GetEnd(this CommonMessageID self)
		{
			return GetEnd();
		}

		public static CommonMessageID FindID(string enumName)
		{
			for (CommonMessageID commonMessageID = CommonMessageID.Reset; commonMessageID < CommonMessageID.End; commonMessageID++)
			{
				if (commonMessageID.GetEnumName() == enumName)
				{
					return commonMessageID;
				}
			}
			return CommonMessageID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this CommonMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this CommonMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this CommonMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this CommonMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}
	}
}
