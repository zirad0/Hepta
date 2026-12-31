using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;

namespace Hepta
{
    // Only body text. No shell handlers, external relationships, scripts or linked files.
    internal static class DocumentText
    {
        const int Limit = 16000000;
        public static bool Supports(string file)
        {
            string ext = Engine.Ext(file);
            return ext == "docx" || ext == "odt";
        }
        public static string Read(string file, CancellationToken token)
        {
            string message = OutputOptions.Current.Message("doc.invalid");
            bool word = Engine.Ext(file) == "docx";
            string part = word ? "word/document.xml" : "content.xml";
            try
            {
                token.ThrowIfCancellationRequested();
                using (var zip = ZipFile.OpenRead(file))
                {
                    if (zip.Entries.Count > 10000 || zip.Entries.Count(x=>x.FullName == part) != 1)
                        throw new InvalidDataException();
                    var entry = zip.GetEntry(part);
                    if (entry.Length > Limit) throw new InvalidDataException();
                    var options = new XmlReaderSettings { DtdProcessing=DtdProcessing.Prohibit, XmlResolver=null, MaxCharactersInDocument=Limit };
                    using (var stream = entry.Open())
                    using (var xml = XmlReader.Create(stream, options))
                    {
                        XNamespace office = "urn:oasis:names:tc:opendocument:xmlns:office:1.0";
                        XNamespace text = word ? "http://schemas.openxmlformats.org/wordprocessingml/2006/main" : "urn:oasis:names:tc:opendocument:xmlns:text:1.0";
                        if (xml.MoveToContent()!=XmlNodeType.Element) throw new InvalidDataException();
                        if (word && xml.NamespaceURI=="http://purl.oclc.org/ooxml/wordprocessingml/main")
                            text = xml.NamespaceURI;
                        if (xml.LocalName != (word ? "document" : "document-content") || xml.NamespaceURI != (word ? text : office).NamespaceName)
                            throw new InvalidDataException();
                        int body=-1, paragraph=-1, run=-1, skip=-1;
                        bool seen=false;
                        var buffer = new StringBuilder();
                        while (xml.Read())
                        {
                            token.ThrowIfCancellationRequested();
                            if (xml.Depth>128 || buffer.Length > Limit) throw new InvalidDataException();
                            if (skip >= 0)
                            {
                                if (xml.Depth==skip && xml.NodeType==XmlNodeType.EndElement) skip=-1;
                                continue;
                            }
                            if (xml.NodeType==XmlNodeType.EndElement)
                            {
                                if (xml.Depth==run) run=-1;
                                if (xml.Depth==paragraph) { buffer.AppendLine(); paragraph=-1; }
                                if (xml.Depth==body) body=-1;
                                continue;
                            }
                            if (xml.NodeType==XmlNodeType.Text || xml.NodeType==XmlNodeType.SignificantWhitespace ||
                                xml.NodeType==XmlNodeType.Whitespace || xml.NodeType==XmlNodeType.CDATA)
                            {
                                if (paragraph>=0 && (!word || run>=0)) buffer.Append(xml.Value);
                                continue;
                            }
                            if (xml.NodeType!=XmlNodeType.Element) continue;
                            string name = xml.LocalName;
                            if (body<0)
                            {
                                if (word ? xml.Depth==1 && xml.NamespaceURI==text.NamespaceName && name=="body"
                                         : xml.Depth==2 && xml.NamespaceURI==office.NamespaceName && name=="text")
                                {
                                    if (seen || xml.IsEmptyElement) throw new InvalidDataException();
                                    seen = true;
                                    body = xml.Depth;
                                }
                                continue;
                            }
                            if ((word && xml.NamespaceURI==text.NamespaceName && (name=="del" || name=="moveFrom")) ||
                                (!word && (xml.NamespaceURI==office.NamespaceName && name=="annotation" ||
                                 xml.NamespaceURI==text.NamespaceName && (name=="tracked-changes" || name=="note"))))
                            {
                                if (!xml.IsEmptyElement) skip=xml.Depth;
                                continue;
                            }
                            if (xml.NamespaceURI!=text.NamespaceName) continue;
                            if (name=="p" || (!word && name=="h"))
                            {
                                if (paragraph>=0) throw new InvalidDataException();
                                if (xml.IsEmptyElement) buffer.AppendLine();
                                else paragraph=xml.Depth;
                            }
                            else if (paragraph>=0)
                            {
                                if (word && name=="t" && !xml.IsEmptyElement) run=xml.Depth;
                                if (name=="tab") buffer.Append('\t');
                                if (word ? name=="br" || name=="cr" : name=="line-break") buffer.AppendLine();
                                if (!word && name=="s")
                                {
                                    int spaces;
                                    if (!int.TryParse(xml.GetAttribute("c",text.NamespaceName) ?? "1",out spaces) || spaces<1 || spaces>65536)
                                        throw new InvalidDataException();
                                    buffer.Append(' ',spaces);
                                }
                            }
                        }
                        var result = buffer.ToString();
                        if (!seen || string.IsNullOrWhiteSpace(result)) throw new InvalidDataException();
                        return result;
                    }
                }
            }
            catch (XmlException e) { throw new InvalidDataException(message,e); }
            catch (InvalidDataException e) { throw new InvalidDataException(message,e); }
        }
    }
}
