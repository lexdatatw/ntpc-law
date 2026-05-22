using System;
using System.Collections;
using System.Text.RegularExpressions;

	/// <summary>
	/// StringMarker 的摘要描述。
	/// </summary>
	public class Highlighter 
	{
		private string strInput;
		private string strKeys;
		private string strTagBefore;
		private string strTagAfter;
		private string strOperator = @"[\(\)\+\-\!\|&]+";
		private string[] Keys;

		/// <summary>
		/// 建構子
		/// </summary>
		public Highlighter() 
		{
		}

		/// <summary>
		/// 建構子
		/// </summary>
		/// <param name="Input">要標示的文章或字串</param>
		/// <param name="MarkKeys">標示字詞（可用布林運算符號）</param>
		/// <param name="TagBegin">加在標示字詞前面的Tag</param>
		/// <param name="TagEnd">加在標示字詞後面的Tag</param>
		public Highlighter(string input, string keywords, string tagBefore, string tagAfter)
		{
			this.Input = input;
			this.Keywords = keywords;
			this.TagBefore = tagBefore;
			this.TagAfter = tagAfter;
		}

		/// <summary>
		/// 要標示的文章或字串
		/// </summary>
		public string Input
		{
			set 
			{
				strInput = value;
			}
		}

		/// <summary>
		/// 標示字詞（可用布林運算符號）
		/// </summary>
		public string Keywords
		{
			set 
			{
				strKeys = value;
				ParseKeys(strKeys);
			}
		}

		/// <summary>
		/// 加在標示字詞前的 Tag
		/// </summary>
		public string TagBefore
		{
			set 
			{
				strTagBefore = value;
			}
		}

		/// <summary>
		/// 加在標示字詞後的 Tag
		/// </summary>
		public string TagAfter 
		{
			set 
			{
				strTagAfter = value;
			}
		}

		/// <summary>
		/// 解析關鍵字詞
		/// </summary>
		/// <param name="keyStr">關鍵字詞字串</param>
		public void ParseKeys(string keyStr) 
		{
			if(!String.IsNullOrEmpty(keyStr)) 
			{
				Regex reParse = new Regex(strOperator);
				Keys = reParse.Split(keyStr);
			}
		}

		/// <summary>
		/// 將關鍵字詞轉換為 Pattern
		/// </summary>
		/// <param name="keyStr">關鍵字詞</param>
		/// <returns>轉換後的 Pattern 字串</returns>
		private string KeyPattern(string keyStr) 
		{
			string s = "";
			for (int i=0;i<keyStr.Length;i++) 
			{
				s += keyStr[i] + @"[\r\n\s　]*";
			}
			return s;

		}

		/// <summary>
		/// 標示關鍵字詞
		/// </summary>
		/// <returns>加上標示 Tag 的本文內容</returns>
		public string Highlight() 
		{
			if (Keys != null)
			{
				for (int i=0;i<Keys.Length;i++) 
				{
					if (Keys[i].Trim().Length >0) 
					{
						Regex re = new Regex(KeyPattern(Keys[i]), RegexOptions.IgnoreCase);
						strInput = re.Replace(strInput, new MatchEvaluator(ReplaceKeyWords));
					}
				}
			}
			return strInput;
		}

		/// <summary>
		/// 標示關鍵字詞 For 標示字詞
		/// </summary>
		/// <returns>加上標示 Tag 的本文內容</returns>
		public string HighlightForNotOk() 
		{
			Regex re = new Regex(KeyPattern(strKeys));
			strInput = re.Replace(strInput, new MatchEvaluator(ReplaceKeyWords));
			return strInput;
		}

		/// <summary>
		/// 代換比對字串
		/// </summary>
		/// <param name="m"></param>
		/// <returns></returns>
		private string ReplaceKeyWords(Match m) 
		{
			return strTagBefore + m.Value + strTagAfter; 
		}
	}

