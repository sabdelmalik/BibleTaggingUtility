using BibleTaggingUtil.Strongs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BibleTaggingUtil
{
    [Serializable()]
    public class VerseWord : ICloneable
    {
        public readonly List<TahotSubWord> TahotSubWords = new List<TahotSubWord>();
        public VerseWord(string ancientWord,
            string english,
            StrongsCluster strong,
            StrongsCluster dStrong,
            string transliteration,
            string reference,
            MorphologyTag morphology = null,
            string rootStrong = "", 
            string wordType = "", 
            string altVerseNumber = "", 
            string wordNumber = "", 
            string meaningVar = "", 
            string dictForm = "", 
            string dictGloss = "", 
            string altStrongs = "", 
            string conjoin = "")
        {
            this.Reference = reference;
            if (Reference == "Luk 24:11")
            {
                int x = 0;
            }
            Testament = Utils.GetTestament(reference);

            if (this.Testament == BibleTestament.OT)
                this.Hebrew = ancientWord;
            else if (this.Testament == BibleTestament.NT)
                this.Greek = ancientWord;

            this.Word = english;
            this.Strong = strong;
            this.dStrong = dStrong;
            RootStrong = rootStrong;
            Morphology = morphology == null? new MorphologyTag("","") : morphology;
            if (this.Testament == BibleTestament.NT)
            {
                if (Strong.Strongs.Count == 1)
                {
                    Strong.Strongs[0].Morph = morphology;
                }
                if (dStrong.Strongs.Count == 1)
                {
                    dStrong.Strongs[0].Morph = morphology;
                }
            }


            this.Transliteration = transliteration;
            WordType = wordType;
            AltVerseNumber = altVerseNumber;
            WordNumber = wordNumber;
            MeaningVar = meaningVar;
            DictForm = dictForm;
            DictGloss = dictGloss;
            this.VarUsed = false;
            this.VarCorrected = false;
            this.AltStrongs = altStrongs;
            ConjoinWord = string.Empty;
            int idx = conjoin.IndexOf('»');
            if(idx > 0)
                ConjoinWord = conjoin.Substring(idx + 1);

            bool useVar = false;
            if (!string.IsNullOrEmpty(meaningVar))
            {
                int varSourceIndex = meaningVar.IndexOf("in:");
                if (varSourceIndex > 0 && meaningVar.Substring(varSourceIndex+3).Contains("TR"))
                {
                    useVar = true;
                }
            }
            if (Properties.TargetBibles.Default.UseGrkMeaningVar && useVar)
             {
                // e.g. Rev.22.14#03=N(K)O … ποιοῦντες (T=poiountes) doing - G4160=V-PAP-NPM in: TR+Byz 
                //                string pattern = @"^([\u0300-\u03FF\u1F00-\u1FFF\s]+)\s+\([otOT]\=([a-zA-Z\u0100-\u01FF\u1F00-\u1FFF\s']+)\)\s+([a-zA-Z0-9\u2000-\u206F\s<>\[\]\-]+)\s+\-\s+(G[\d]*)\=([-a-zA-Z0-9]+)\s.*";//\s\-\s(G{\d.)\=([-a-zA-Z]+)\s";
                //string pattern = @"^([\u0300-\u03FF\u1F00-\u1FFF\s]+)\s+\([otOT]\=([a-zA-Z\u0100-\u01FF\u1F00-\u1FFF\s']+)\)\s+([a-zA-Z0-9\u2000-\u206F\s<>\[\]\-]+)\s+\-\s+([-a-zA-Z0-9=+\s]+)\s.*";//\s\-\s(G{\d.)\=([-a-zA-Z]+)\s";

                //meaningVar = "δεσμοῖς μου (T=desmois mou) my imprisonments - G1199=N-DPM + G0846|G3165«G3450=P-1GS in: TR+Byz";
                meaningVar = meaningVar.Replace("|", "?").Replace("«", "!");
                string pattern = @"^([\u0300-\u03FF\u1F00-\u1FFF\s]+)\s+\([otOT]\=([a-zA-Z\u0100-\u01FF\u1F00-\u1FFF\s']+)\)\s+([a-zA-Z0-9\u2000-\u206F\s<>\[\]\-]+)\s+\-\s+([-a-zA-Z0-9=+\?\!\s]+)\s.*";//\s\-\s(G{\d.)\=([-a-zA-Z]+)\s";
                Match match = Regex.Match(meaningVar, pattern);
                if(match.Success)
                {
                    this.Greek = match.Groups[1].Value;
                    this.Transliteration = match.Groups[2].Value;
                    this.Word = match.Groups[3].Value;
                    //this.RootStrong = match.Groups[4].Value;
                    //this.Morphology = match.Groups[5].Value;
                    this.RootStrong = string.Empty;
                    this.Morphology = new MorphologyTag("","");
                    string[] strongMorphs = match.Groups[4].Value.Split('+');
                    string tempMorph = string.Empty;
                    foreach (string strongMorph in strongMorphs)
                    {
                        string[] parts = strongMorph.Trim().Split('=');
                        string temp = parts[0];
                        if (temp.Contains("?") || temp.Contains("!"))
                        {
                            int last = temp.LastIndexOf("G");
                            temp = temp.Substring(last);
                        }
                        RootStrong += temp + " ";
                        tempMorph += parts[1] + "/";
                    }
                    RootStrong = RootStrong.Trim();
                    Morphology = new MorphologyTag("",tempMorph.Trim('/'));

                    this.DictForm = this.Greek;
                    this.DictGloss = this.Word;
                    this.Strong = new StrongsCluster();
                    this.Strong.Add(RootStrong);

                    this.VarUsed = true;
                }
                else
                {
                    string x = reference;
                }
            }

            if (this.Testament == BibleTestament.OT)
            {
                string[] englishWords = english.Replace("//", "/").Split(new char[] { '/' }, StringSplitOptions.TrimEntries);
                string[] hebrewWords = ancientWord.Replace("  ", " ").Split(new char[] { ' ' }, StringSplitOptions.TrimEntries);
                if (Utils.IsReferenceAramaic(this.Reference) && 
                    englishWords.Length == 2 && 
                    hebrewWords.Length == 2 && 
                    hebrewWords[1] == "א")
                {
                    if (englishWords[0] == "<the>")
                    {
                        englishWords[0] = englishWords[1];
                        englishWords[1] = "<the>";
                    }
                }
                string[] lexicalForms = DictForm.Replace(";;", ";").Split(';');
                string[] glosses = DictGloss.Replace(";;", ";").Split(';');
                List<MorphologyTag> morphs = GetMorphologyTags(Morphology.ToString());
                //string[] morphs = morphology.Split('/');
                string[] transliterations = transliteration.Replace(";;", ";").Split(';');
                string[] rootStrongs = rootStrong.Replace(";;", ";").Split(';');
                if (ancientWord.Contains("־"))
                {
                    int hebrewWordsCount = hebrewWords.Length;
                    int indx = -1;
                    for (int i = 0; i < hebrewWords.Length; i++)
                    {
                        if (hebrewWords[i] == "־")
                        {
                            indx = i;
                            break;
                        }
                    }
                    // if we found the maqqef, remove it from the hebrewWords array
                    if (indx != -1)
                    {
                        var temp = new List<string>(hebrewWords);
                        temp.RemoveAt(indx);
                        hebrewWords = temp.ToArray();

                        // also remove it from the other arrays if their lengths are the same as hebrewWords
                        if (lexicalForms.Length == hebrewWordsCount && lexicalForms[indx] == "־")
                        {
                            temp = new List<string>(lexicalForms);
                            temp.RemoveAt(indx);
                            lexicalForms = temp.ToArray();
                        }
                        if (glosses.Length == hebrewWordsCount && glosses[indx] == "link")
                        {
                            temp = new List<string>(glosses);
                            temp.RemoveAt(indx);
                            glosses = temp.ToArray();
                        }
                        if (transliterations.Length == hebrewWordsCount && transliterations[indx] == "-")
                        {
                            temp = new List<string>(transliterations);
                            temp.RemoveAt(indx);
                            transliterations = temp.ToArray();
                        }
                        if (rootStrongs.Length == hebrewWordsCount && rootStrongs[indx] == "H9014")
                        {
                            temp = new List<string>(rootStrongs);
                            temp.RemoveAt(indx);
                            rootStrongs = temp.ToArray();
                        }
                        if (englishWords.Length == hebrewWordsCount && englishWords[indx] == "-")
                        {
                            temp = new List<string>(englishWords);
                            temp.RemoveAt(indx);
                            englishWords = temp.ToArray();
                        }
                    }
                }

                string[][] arrays = { englishWords, hebrewWords, lexicalForms, glosses, morphs.Select(m => m.Morphology).ToArray(), transliterations, rootStrongs};
                bool allSameLength = arrays.All(a => a.Length == arrays[0].Length);
                if(!allSameLength)
                {
                    int x = 0;
                    throw new Exception("All arrays must be the same length for verse " + reference);
                }
                string root = string.Empty;
                for (int i = 0; i < englishWords.Length; i++)
                {
                    string strg = rootStrongs[i];
                    bool isRoot = false;
                    if (strg.Contains('{'))
                    {
                        isRoot = true;
                        strg = strg.Replace("{", "").Replace("}", "");
                        // do we have a positional suffix? e.g. H0935G_A or H0935G_B OR H0935G_a
                        if (this.Strong.ToString().Contains('_'))
                        {
                            // it is possible to have two roots
                            // e.g. Gen.30.11#03=Q(K)	בָּ֣א//גָ֑ד	be.//gad	it has come//good fortune	{H0935G}//{H1409}
                            // iterate through the strongs and find the one that matches the rootStrongs[i] and get its suffix
                            foreach (StrongsNumber sn in this.Strong.Strongs)
                            {
                                if (sn.ToString().StartsWith(strg) && sn.ToString().Contains('_'))
                                {
                                    string suffix = sn.ToString().Substring(sn.ToString().IndexOf('_'));
                                    strg += suffix;
                                    break;
                                }
                            }
                        }
                        root += string.IsNullOrEmpty(root) ? strg : " " + strg;
                    }
                    MorphologyTag morph = morphs[i];
                    TahotSubWords.Add(new TahotSubWord(
                        englishWords[i].Replace("{", "").Replace("}", ""),
                        hebrewWords[i].Replace("{", "").Replace("}", ""),
                        altVerseNumber,
                        wordNumber,
                        wordType,
                        lexicalForms[i].Replace("{", "").Replace("}", ""),
                        glosses[i].Replace("{", "").Replace("}", ""),
                        morph,
                        meaningVar,
                        transliterations[i].Replace("{", "").Replace("}", ""),
                        altStrongs,
                        strg,
                        new StrongsCluster(new string[] { strg }, new List<MorphologyTag> {new MorphologyTag("", morph.Morphology) }),
                        isRoot
                    ));
                }
                if(root == string.Empty)
                {
                    int x = 0;
                    throw new Exception($"Expected a root strong number for word# {wordNumber} of verse {reference}");
                }
                // Append the root to the other etries
                if(TahotSubWords.Count > 1)
                {
                    foreach (TahotSubWord subWord in TahotSubWords)
                    {
                        if (!subWord.IsRoot)
                        {
                            subWord.RootStrongs += "-" + root;
                            subWord.Tag = new StrongsCluster(new string[] { subWord.RootStrongs }, new List<MorphologyTag> { new MorphologyTag("", subWord.Morphology.Morphology) });
                        }
                    }
                }
            }

        }

        public List<MorphologyTag> GetMorphologyTags(string morphology)
        {
            List<MorphologyTag> tags = new List<MorphologyTag>();
            string[] morphs = morphology.Split('/');
            // the first morf has the language prefix G or H or A,
            // we need to remove it from the first morph and use it for all morphs
            string lang = string.Empty;
            if (morphs.Length > 0)
            {
                string firstMorph = morphs[0];
                if (firstMorph.Length > 1 && (firstMorph[0] == 'G' || firstMorph[0] == 'H' || firstMorph[0] == 'A'))
                {
                    lang = firstMorph[0].ToString();
                    morphs[0] = firstMorph.Substring(1);
                }
            }
            // now create the MorphologyTag objects
            foreach (string morph in morphs)
            {
                if (!string.IsNullOrEmpty(morph))
                {
                    tags.Add(new MorphologyTag(lang, morph.Replace("{", "").Replace("}", "")));
                }
            }
            return tags;
        }
        public VerseWord(string word, StrongsCluster strong, string reference)
        {
            this.Reference = reference;
            Testament = Utils.GetTestament(reference);

            this.Word = word;
            this.Strong = strong;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="word"></param>
        /// <param name="strong">strongs in the form &lt;G1234A&gt;  &lt;G5678A&gt; - may not have the enclosing angle brackets
        /// </param>
        /// <param name="reference"></param>
        public VerseWord(string word, string strong, string reference)
        {
            this.Reference = reference;
            Testament = Utils.GetTestament(reference);
            this.Word = word;
            this.Strong = new StrongsCluster();
            this.Strong.Add(strong);
        }


        public BibleTestament Testament { get; private set; }
        public string MeaningVar { get; private set; }
        public string AltVerseNumber { get; private set; }
        public string WordNumber { get; private set; }
        public string ConjoinWord { get; private set; }

        public string Hebrew { get; private set; }
        public string Greek { get; private set; }
        public string Word { get; set; }
        public string DictForm { get; private set; }
        public string DictGloss { get; private set; }
        public string AltStrongs { get; private set; }
        public StrongsCluster Strong { get; set; }
        public StrongsCluster dStrong { get; set; }

        public String StrongStringEx
        {
            get
            {
                return this.Strong.ToString();
            }
        }

        public String StrongString
        {
            get
            {
                return this.Strong.ToString();
            }
            set
            {
                this.Strong.Set(value);
            }
        }

        public String StrongStringS
        {
            get
            {
                return this.Strong.ToStringS();
            }
        }


        public int WordIndex { get; set; }
        public string Transliteration { get; private set; }
        public string Reference { get; private set; }
        public MorphologyTag Morphology { get; private set; }
        public string RootStrong { get; private set; }
        public string WordType { get; private set; }
        public bool VarUsed { get; private set; }
        public bool VarCorrected { get; set; }

        public override string ToString()
        {
            return Reference + ": " + Word + this.StrongString;
        }

        /// <summary>
        /// Constructs an OSIS w tag. 
        /// Strongs are either sStrong or dStrong depending on settings.
        /// </summary>
        public string OsisWord
        {
            get 
            { 
                string result = string.Empty;

                if (Strong.Count == 0 || (Strong.Count == 1 && Strong[0].IsEmpty))
                {
                    result = string.Format("<w>{0}</w>", Word);
                }
                else
                {
                    string strongStr = string.Empty;
                    string morphStr = string.Empty;
                    int validCount = 0;
                    foreach (StrongsNumber number in Strong.Strongs)
                    {
                        if(!string.IsNullOrEmpty(number.ToStringD()))
                            validCount++;
                    }
                    foreach (StrongsNumber number in Strong.Strongs)
                    {
                        // check if we need to include this strong number
                        string strongNum = number.ToStringD();
                        bool include = !string.IsNullOrEmpty(strongNum);
                        if (include && validCount > 1)
                        {
                            if (Testament == BibleTestament.NT)
                                include = !Properties.OsisFileGeneration.Default.GreekTagsToExclude.Contains(strongNum);
                            else
                                include = !Properties.OsisFileGeneration.Default.HebrewTagsToExclude.Contains(strongNum);
                            if(!include) validCount--;
                        }

                        if (include)
                        {
                            if (Properties.OsisFileGeneration.Default.UseDisambiguatedStrong)
                                strongStr += string.Format(" strong:{0}", number.ToStringD());
                            else
                                strongStr += string.Format(" strong:{0}", number.ToStringS());
                            if(!string.IsNullOrEmpty(number.Morph.ToString()))
                                morphStr += $" {number.Morph}";
                        }
                    }
                    if (!string.IsNullOrEmpty(strongStr))
                    {
                        string w = Word;
                        char[] special = {'.','\'', '"', ',', '?', '’', '‘', '”', '“' }; 
                        string suffix = string.Empty;
                        string prefix = string.Empty;
                        while(true)
                        {
                                if (special.Contains(w[w.Length - 1]))
                                {
                                    suffix = w[w.Length - 1] + suffix;
                                    w = w.Substring(0, w.Length - 1);
                                }
                                else
                                    break;
                        }
                        while (true)
                        {
                            if (special.Contains(w[0]))
                            {
                                prefix += w[0];
                                w = w.Substring(1);
                            }
                            else
                                break;
                        }

                        result = morphStr == string.Empty ?
                            $"{prefix}<w lemma=\"{strongStr.Trim()}\">{w}</w>{suffix}" :
                            $"{prefix}<w lemma=\"{strongStr.Trim()}\" morph=\"{morphStr.Trim()}\">{w}</w>{suffix}";
                    }
                    else
                        result = string.Format("<w>{0}</w>", Word);
                }
                return result; 

            }
        }
        public static VerseWord operator +(VerseWord a, VerseWord b)
        {
            return new VerseWord(
                (a.Word + " " + b.Word).Trim(),
                (a.Strong + b.Strong),
                a.Reference
                );
        }

        /// <summary>
        /// Implements "deep" copy for StrongsCluster
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            VerseWord newWord = (VerseWord) MemberwiseClone();
            newWord.Strong = new StrongsCluster(Strong.Strongs);

            return newWord;
        }


        #region OSIS XML Support
        public int OsisTagIndex { get; internal set; }
        public int OsisTagLevel { get; internal set; }

        #endregion OSIS XML Support

    }
}
