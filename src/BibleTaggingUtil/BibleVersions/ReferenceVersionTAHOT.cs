using BibleTaggingUtil.Strongs;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using static System.Net.Mime.MediaTypeNames;

namespace BibleTaggingUtil.BibleVersions
{
    public class ReferenceVersionTAHOT : BibleVersion
    {

        public ReferenceVersionTAHOT(BibleTaggingForm container) : base(container, 23145) { }

        /// <summary>
        /// Verse words dictionary
        /// key: the word number in the verse
        /// Value: a populated VerseWord instance
        /// </summary>
        private Verse verseWords = null;
        private string currentVerseRef = string.Empty;

        /// <summary>
        /// Bible Dictionary
        /// Key: verse reference (xxx c:v) xxx = book name, c = chapter number, v = verse number
        /// </summary>
        // private Dictionary<string, Dictionary<int, VerseWord>> bible = new Dictionary<string, Dictionary<int, VerseWord>>();

        string textFilePath = string.Empty;


        enum STATE
        {
            START,
            STRONG,
            HEBREW,
            ENGLISH
        }
        private void SaveUpdates()
        {
            using (StreamWriter outputFile = new StreamWriter(@"C:\temp\toth.txt"))
            {
                for (int i = 0; i < bible.Keys.Count; i++)
                {
                    string[] keys = bible.Keys.ToArray();
                    string verRef = keys[i];


                    try
                    {
                        Verse words = bible[verRef];
                        VerseWord vw = words[0];
                        string verse = vw.Word + " [" + vw.Hebrew + "]";

                        verse += " " + vw.Strong.ToStringBracketed();
                        for (int k = 1; k < words.Count; k++)
                        {
                            verse += " " + (words[k].Word + " [" + words[k].Hebrew + "]");
                            verse += " " + words[k].Strong.ToStringBracketed();
                         }
                        string line = string.Format("{0:s} {1:s}", verRef, verse);
                        outputFile.WriteLine(line);
                    }
                    catch (Exception ex)
                    {
                        var cm = System.Reflection.MethodBase.GetCurrentMethod();
                        var name = cm.DeclaringType.FullName + "." + cm.Name;
                        Tracing.TraceException(name, ex.Message);
                    }


                }


                //for (int i = 0; i < targetVersion.Keys.Count; i++)
                //{
                //    string key = targetVersion.Keys.ToArray()[i];
                //    string line = string.Format("{0:s} {1:s}", key, targetVersion[key]); 
                //    outputFile.WriteLine(line); 
                //}

            }


        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="wordLine"></param>
        override protected void ParseLine(string wordLine)
        {
            if(BibleName == "TOTHT")
                ParseLineTOTHT(wordLine);
            else if(BibleName.StartsWith("TAHOT"))
                ParseLineTAHOT(wordLine);
        }

        protected void ParseLineTOTHT(string wordLine)
        {
            if (string.IsNullOrEmpty(wordLine))
                return;

            /*
             * Gen.1.1-01	Gen.1.1-01	בְּרֵאשִׁית	בְּ/רֵאשִׁ֖ית	HR/Ncfsa	H9003=ב=in/H7225=רֵאשִׁית=first_§1_beginning
             * 
             * [0]	"00 Ref in Heb"	                "Gen.1.1-01"
             * [1]	"KJV ref : source"	            "Gen.1.1-01"
             * [2]	"Pointed"                   	"בְּרֵאשִׁית"
             * [3]	"Accented"	                    "בְּ/רֵאשִׁ֖ית"
             * [4]	"Morphology"	                "HR/Ncfsa"
             * [5]	"Extended Strongs "	            "H9003=ב=in/H7225=רֵאשִׁית=first_§1_beginning"
             */

            Match match = Regex.Match(wordLine, @"^\w\w\w\.\d+\.\d+\-\d+\.?\w?\t");
            if (!match.Success)
                return;

            string[] lineParts = wordLine.Split('\t');

            string verseRef = string.Empty;

            // get verse reference
            // Gen.1.1-01
            // word number may be followed by
            // "k" for Ketiv or "q" for Qere or "x" for proposed missing word
            // we only use k (the version found in the main text)
            if (lineParts[1].EndsWith('q') || lineParts[1].EndsWith('x'))
                return;
            match = Regex.Match(lineParts[1], @"(\w\w\w)\.(\d+)\.(\d+)\-(\d+)\w?");
            if (!match.Success)
            {
                Console.WriteLine(wordLine);
            }

            verseRef = string.Format("{0} {1}:{2}", match.Groups[1].Value,
                                                    match.Groups[2].Value.TrimStart('0'),
                                                    match.Groups[3].Value.TrimStart('0'));

            if (string.IsNullOrEmpty(currentVerseRef))
            {
                // very first verse
                currentVerseRef = verseRef;
                verseWords = new Verse();
            }

            if (verseRef != currentVerseRef)
            {
                // we are moving to a new verse
                // save the completed verse
                //bible.Add(currentVerseRef, verseWords);
                currentVerseRef = verseRef;
                verseWords = new Verse();

                currentVerseCount++;
                container.UpdateProgress("Loading " + bibleName, (100 * currentVerseCount) / totalVerses);

            }
            string morphology = lineParts[4];

            // 1. get Hebrew word parts
            // we use the Accented
            string hebrewWord = lineParts[3];
            string[] hebrewWordParts = hebrewWord.Split('/');
            string[] extendedStrongParts = lineParts[5].Split('/');

            for (int i = 0; i < extendedStrongParts.Length; i++)
            {
                string englishWord = string.Empty;
                string hebrew = string.Empty;
                //string[] strongRefs = null;

                StrongsCluster strongList = new StrongsCluster();
                string part = string.Empty;

                string st = extendedStrongParts[i].Trim();
                if (string.IsNullOrEmpty(st)) continue;

                string[] strings = st.Split('=');
                if (strings.Length < 3 && strings.Length > 4)
                {
                    Tracing.TraceException(MethodBase.GetCurrentMethod().Name, "Ext strongs does not have three or four parts: " + st);
                    continue;
                }
                hebrew = strings[1];
                englishWord = strings[2];
                int at = englishWord.IndexOf('@');
                if (at > 0)
                    englishWord = englishWord.Substring(0, at);
                //if (strings.Length == 4)
                //    englishWord += strings[3];

                strongList.Add(strings[0]);

                //strongRefs = strongList.ToArray();
                try
                {
                    int wordNumber = verseWords.Count;
                    if (englishWord.ToLower() != "verseend" && strongList[0].Number != 9001 && strongList[0].Number != 9014 && strongList[0].Number != 9015)
                    {
                        verseWords[wordNumber] = new VerseWord(hebrew, englishWord, strongList, strongList, "", currentVerseRef, new MorphologyTag("", morphology));
                        if (bible.ContainsKey(currentVerseRef))
                            bible[currentVerseRef] = verseWords;
                        else
                            bible.Add(currentVerseRef, verseWords);
                    }
                }
                catch (Exception ex)
                {
                    var cm = System.Reflection.MethodBase.GetCurrentMethod();
                    var name = cm.DeclaringType.FullName + "." + cm.Name;
                    Tracing.TraceException(name, ex.Message);
                }

            }

        }

        [Obsolete]
        protected void ParseLine3(string wordLine)
        {
            if (string.IsNullOrEmpty(wordLine))
                return;

            /*
             * Heb (&Eng) Ref & Type	Hebrew	Transliteration	English translation	dStrongs = Lexical = Gloss	Grammar	Meaning Variants	Spelling Variants	Conjoin word	sStrong+Instance	Alt Strongs
             * 
             * Gen.1.1#01=M +T	בְּ/רֵאשִׁ֖ית	be./re.Shit	in/ beginning	H9003=ב=in / {H7225G=רֵאשִׁית=: beginning»first:1_beginning}	HR/Ncfsa			H7225		Gen.1.1-01	Gen.1.1-01	בְּרֵאשִׁית	בְּ/רֵאשִׁ֖ית	HR/Ncfsa	H9003=ב=in/H7225=רֵאשִׁית=first_§1_beginning
             * 
             * [0]	Ref in Heb (Eng) & Type         "Gen.1.1#01=M +T"
             * [1]	Hebrew	                        "בְּ/רֵאשִׁ֖ית"
             * [2]  Transliteration                 "be./re.Shit"
             * [3]	English translation             "in/ beginning"
             * [4]	dStrongs = Lexical = Gloss      "H9003=ב=in / {H7225G=רֵאשִׁית=: beginning»first:1_beginning}"
             * [5]  Grammar                         "HR/Ncfsa"
             * [6]  Meaning Variants                ""
             * [7]  Spelling Variants               ""
             * [8]  Conjoin word                    "H7225"
             * [9]  sStrong+Instance                ""
             * [10] Alt Strongs                     ""
             */

            Match match = Regex.Match(wordLine, @"^\w\w\w\.\d+\.\d+\#\d+\=");
            if (!match.Success)
                return;

            string[] lineParts = wordLine.Split('\t');

            string verseRef = string.Empty;

            // get verse reference
            // Gen.1.1-01
            // word number may be followed by
            // "k" for Ketiv or "q" for Qere or "x" for proposed missing word
            // we only use k (the version found in the main text)
            //if (lineParts[1].EndsWith('q') || lineParts[1].EndsWith('x'))
            //    return;

            match = Regex.Match(lineParts[0], @"(\w\w\w)\.(\d+)\.(\d+)\#(\d+)\=.?");
            if (!match.Success)
            {
                Console.WriteLine(wordLine);
            }

            verseRef = string.Format("{0} {1}:{2}", match.Groups[1].Value,
                                                    match.Groups[2].Value.TrimStart('0'),
                                                    match.Groups[3].Value.TrimStart('0'));

            if (string.IsNullOrEmpty(currentVerseRef))
            {
                // very first verse
                currentVerseRef = verseRef;
                verseWords = new Verse();
            }

            if (verseRef != currentVerseRef)
            {
                // we are moving to a new verse
                // save the completed verse
                //bible.Add(currentVerseRef, verseWords);
                currentVerseRef = verseRef;
                verseWords = new Verse();

                currentVerseCount++;
                container.UpdateProgress("Loading " + bibleName, (100 * currentVerseCount) / totalVerses);

            }

            // 1. get Hebrew word parts
            // we use the Accented
            string hebrewWord = lineParts[1];
            string transliteration = lineParts[2];
            //string grammar = lineParts[5];
            string[] hebrewWordParts = hebrewWord.Split('/');
            string[] extendedStrongParts = lineParts[4].Split('/');
            string[] grammerParts = lineParts[5].Split('/');

            for (int i = 0; i < extendedStrongParts.Length; i++)
            {
                string grammar = string.Empty;
                string englishWord = string.Empty;
                string hebrew = string.Empty;
                //string[] strongRefs = null;

                StrongsCluster strongList = new StrongsCluster();
                string part = string.Empty;

                string st = extendedStrongParts[i].Trim();
                if (string.IsNullOrEmpty(st)) continue;

                string[] strings = st.Split('=');
                if (strings.Length < 3 && strings.Length > 4)
                {
                    Tracing.TraceException(MethodBase.GetCurrentMethod().Name, "Ext strongs does not have three or four parts: " + st);
                    continue;
                }
                hebrew = strings[1];
                englishWord = strings[2];
                int at = englishWord.IndexOf('@');
                if (at > 0)
                    englishWord = englishWord.Substring(0, at);
                //if (strings.Length == 4)
                //    englishWord += strings[3];

                strongList.Add(strings[0]);

                //strongRefs = strongList.ToArray();
                try
                {
                    int wordNumber = verseWords.Count;
                    if (englishWord.ToLower() != "verseend" && strongList[0].Number != 9001 && strongList[0].Number != 9014 && strongList[0].Number != 9015)
                    {
                        verseWords[wordNumber] = new VerseWord(hebrew, englishWord, strongList, strongList, "", currentVerseRef, new MorphologyTag("",""));
                        if (bible.ContainsKey(currentVerseRef))
                            bible[currentVerseRef] = verseWords;
                        else
                            bible.Add(currentVerseRef, verseWords);
                    }
                }
                catch (Exception ex)
                {
                    var cm = System.Reflection.MethodBase.GetCurrentMethod();
                    var name = cm.DeclaringType.FullName + "." + cm.Name;
                    Tracing.TraceException(name, ex.Message);
                }

            }

        }



        ParseState pState = ParseState.Initial;

        protected void ParseLineTAHOT(string line)
        {
            if (string.IsNullOrEmpty(line))
                return;

            if (line.StartsWith('#'))  // commented out line
                return;

            //if(line.StartsWith("Gen.30.11#03"))
            if(line.StartsWith("Gen.35.22#14"))
            {
                int x = 0;
            }
            //line = line.Replace("//", "/").Replace("/ /", "/");
            line = line.Replace("/ /", "//");
            /*
             * Heb (&Eng) Ref & Type	Hebrew	Transliteration	English translation	dStrongs = Lexical = Gloss	Grammar	Meaning Variants	Spelling Variants	Conjoin word	sStrong+Instance	Alt Strongs
             * 
             * Gen.1.1#01=M +T	בְּ/רֵאשִׁ֖ית	be./re.Shit	in/ beginning	H9003=ב=in / {H7225G=רֵאשִׁית=: beginning»first:1_beginning}	HR/Ncfsa			H7225		Gen.1.1-01	Gen.1.1-01	בְּרֵאשִׁית	בְּ/רֵאשִׁ֖ית	HR/Ncfsa	H9003=ב=in/H7225=רֵאשִׁית=first_§1_beginning
             * 
             * [0]	Ref in Heb (Eng) & Type         "Psa.31.24(31.25)#02=L"
             * [1]	Hebrew	                        "וְ/יַאֲמֵ֣ץ"
             * [2]  Transliteration                 "ve./ya.'a.Metz"
             * [3]	Translation                     "so/ may it show strength"
             * [4]	dStrongs                        "H9002/{H0553}"
             * [5]  Grammar                         "HC/Vhj3ms"
             * [6]  Meaning Variants                ""
             * [7]  Spelling Variants               ""
             * [8]  Root dStrong+Instance           "H0553"
             * [9]  Alternative Strongs+Instance    ""
             * [10] Conjoin word                    ""
             * [11]  Expanded Strong tags           "H9002=ו=and/{H0553=אָמֵץ=to strengthen}"
             */

            string regexPattern = @"([1-9a-zA-Z]+)\.([0-9]{1,3})\.([0-9]{1,3})(\({0,1}[0-9.]*\){0,1})\#([0-9]{1,4})\=([A-Z]\({0,1}[^)]{0,10}\){0,1})\t([^\t]*)\t([^\t]*)\t([^\t]*)\t([^\t]*)\t([^\t]*)\t([^\t]*)\t([^\t]*)\t([^\t]*)\t([^\t]*)\t([^\t]*)\t([^\t]*)";

            try
            {
                line = line.Trim();
                Match match = Regex.Match(line, regexPattern);
                if (match.Success)
                {
                    /*
                     * Slashes (/) separate segments of words in Strongs, Morph, Hebrew, Transliteration and Word-by-word English, 
                     * and (\) separates punctuation in Strongs and Hebrew. 
                     * Strong numbers have the main word in {curly} brackets 
                     * Transliteration is preceded by the Hebrew word number, and marks stress with an upper case, 
                     * Translation has unspoken words in <angled> brackets and added words in [square] brackets
                     */
                    string bookName = match.Groups[1].Value;
                    string chapterNum = match.Groups[2].Value;
                    string verseNum = match.Groups[3].Value;
                    string altVerseNum = match.Groups[4].Value;
                    string wordNum = match.Groups[5].Value;
                    string wordType = match.Groups[6].Value;
                    string hebrewRaw = match.Groups[7].Value;
                    string transliteration = match.Groups[8].Value.Trim().Replace(";", ",").Replace("/", ";");
                    string english = match.Groups[9].Value;
                    string dStrong = match.Groups[10].Value;
                    string grammar = match.Groups[11].Value;
                    string meaningVar = match.Groups[12].Value;
                    string spellingVar = match.Groups[13].Value;
                    string rootStrong = match.Groups[14].Value;
                    string altdStrong = match.Groups[15].Value;
                    string cojoinWord = match.Groups[16].Value;
                    string expandedStrong = match.Groups[17].Value;

                    string verseRef = string.Format("{0} {1}:{2}", bookName,
                            chapterNum, //.TrimStart('0'),
                            verseNum); //.TrimStart('0'));
                    if(verseRef == "Ezk 47:18" && wordNum == "17")
                    {
                        int n = 0;
                    }

                    //string[] heberewTemp = hebrewRaw.Split('\\');
                    //string hebrew = heberewTemp[0].Replace("/", " ");
                    string[] heberewTemp = hebrewRaw.Replace("/", " ").Split('\\');
                    string hebrew = string.Empty;
                    for (int i = 0; i < heberewTemp.Length; i++)
                    {
                        string h = heberewTemp[i];
                        if (h == "׃") // soof pasuq
                            break;
                        if (h == "פ" || // paseq
                            h == "ס")   // samech sofit
                            continue;
                        hebrew += h + '\\';
                    }
                    hebrew = hebrew.TrimEnd('\\').Trim().TrimEnd('\\');

                    if (verseRef == "Psa 22:16" && wordNum == "07")
                    {
                        int n = 0;
                    }
                    //string[] strongsTemp = dStrong.Replace("{", "").Replace("}", "").Split('\\');
                    string[] strongsParts = rootStrong.Split('/');
                    StrongsCluster strongsList = new StrongsCluster(strongsParts);

                    //  Expanded Strong tags    H9002=ו=and/{H0553=אָמֵץ=to strengthen}"
                    //                          {H1167G=בַּעַל=: master»master:1_master;_leader}/H9023=Ps3m=his
                    //                          {H3478=יִשְׂרָאֵל=Israel»Israel@Gen.25.26-Rev}
                    string[] exParts = expandedStrong.Split('/');
                    string strg = string.Empty;
                    string lex = string.Empty;
                    string gloss = string.Empty;
                    foreach(string exPart in exParts)
                    {
                        bool root = false;
                        string exEntry = exPart.Trim();
                        if (string.IsNullOrEmpty(exEntry))
                        {
                            strg += ";";
                            lex += ";";
                            gloss += ";";
                            continue;
                        }
                        // is it the root
                        int strt = exEntry.IndexOf("{");
                        int end = exEntry.IndexOf("}");
                        if (strt != -1 && end > strt)
                        {
                            root = true;
                            exEntry = exEntry.Substring(strt+1, end - strt - 1).Trim();
                        }

                        int bs = exEntry.IndexOf('\\');
                        if (bs > 0)
                            exEntry = exEntry.Substring(0, bs);

                        string[] parts = exEntry.Trim().Split('=');
                        if(parts.Length == 3)
                        {
                            if (root)
                                strg += $"{{{parts[0].Replace(";", ",")}}};";
                            else
                                strg += $"{parts[0].Replace(";", ",")};";

                            if (root)
                                lex += $"{{{parts[1].Replace(";", ",")}}};";
                            else
                               lex += $"{parts[1].Replace(";", ",")};";

                            // the gloss
                            string gls = parts[2].Trim();
                            if (gls.Contains('»'))
                            {
                                // sub meanings
                                if (gls.Contains('@'))
                                {
                                    // people or place
                                    int idx = gls.IndexOf('»');
                                    gls = gls.Substring(0, idx).Trim();
                                }
                                else
                                {
                                    if (gls.StartsWith(":"))
                                        gls = gls.Substring(1);
                                    int idx = gls.IndexOf('»');
                                    gls = gls.Substring(0, idx).Trim();
                                }
                            }
                            if (root)
                                gloss += $"{{{gls.Replace(";", ",")}}};";
                            else
                                gloss += $"{gls.Replace(";", ",")};";
                        }
                    }
                    dStrong = strg.Trim(';');
                    lex = lex.Trim(';');
                    gloss = gloss.Trim(';');

                    if (string.IsNullOrEmpty(currentVerseRef))
                    {
                        // very first verse
                        currentVerseRef = verseRef;
                        bible[currentVerseRef] = new Verse();
                    }

                    if (verseRef != currentVerseRef)
                    {
                        // we are moving to a new verse
                        // save the completed verse
                        //bible.Add(currentVerseRef, verseWords);
                        currentVerseRef = verseRef;
                        bible[currentVerseRef] = new Verse();

                        currentVerseCount++;
                        container.UpdateProgress("Loading " + bibleName, (100 * currentVerseCount) / totalVerses);
                    }

                    int wordNumber= bible[currentVerseRef].Count;
                    bible[currentVerseRef][wordNumber] = new VerseWord(hebrew, english, strongsList, strongsList, transliteration, currentVerseRef, new MorphologyTag("",grammar), dStrong, wordType, altVerseNum, wordNum, meaningVar, lex, gloss, altStrongs: altdStrong);
                }
                else // not a word line
                    return;


            }
            catch (Exception ex)
            {
                var cm = System.Reflection.MethodBase.GetCurrentMethod();
                var name = cm.DeclaringType.FullName + "." + cm.Name;
                Tracing.TraceException(name, ex.Message);
            }
        }
    }
}
        
