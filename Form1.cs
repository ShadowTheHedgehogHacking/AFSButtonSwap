using AFSLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AFSButtonSwap {
    public partial class Form1 : Form {

        public Form1() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            var dialog = new Ookii.Dialogs.WinForms.VistaOpenFileDialog {
                Filter = "AFS files (*.afs)|*.afs|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() != DialogResult.OK)
                return;
            var data = File.ReadAllBytes(dialog.FileName);

            var gameCubeLineIndexes = new List<int>();
            var xboxLineIndexes = new List<int>();
            var ps2LineIndexes = new List<int>();

            var changeToPs2 = radioButton_PS2.Checked && !radioButton_Xbox.Checked;
            var changeToXbox = !radioButton_PS2.Checked && radioButton_Xbox.Checked;

            if (AfsArchive.TryFromFile(data, out var afsArchive)) {
                for (int i = 0; i < afsArchive.Files.Count; i++) {
                    if (afsArchive.Files[i].Name.Contains("gc_"))
                    {
                        gameCubeLineIndexes.Add(i);
                    }
                }

                if (changeToPs2)
                {
                    // PS2
                    foreach (int index in gameCubeLineIndexes)
                    {
                        var originalName = afsArchive.Files[index].Name;
                        var nameToFind = originalName.Replace("gc_", "_");
                        for (int i = 0; i < afsArchive.Files.Count; i++)
                        {
                            if (afsArchive.Files[i].Name == nameToFind)
                            {
                                ps2LineIndexes.Add(i);
                                var ps2Data = afsArchive.Files[i].Data;
                                var gcData = afsArchive.Files[index].Data;
                                afsArchive.Files[index].Data = ps2Data;
                                afsArchive.Files[i].Data = gcData;
                                break;
                            }
                        }
                    }
                } else if (changeToXbox)
                {
                    // Xbox
                    foreach (int index in gameCubeLineIndexes)
                    {
                        var originalName = afsArchive.Files[index].Name;
                        var nameToFind = originalName.Replace("gc_", "xb_");
                        for (int i = 0; i < afsArchive.Files.Count; i++)
                        {
                            if (afsArchive.Files[i].Name == nameToFind)
                            {
                                xboxLineIndexes.Add(i);
                                var xboxData = afsArchive.Files[i].Data;
                                var gcData = afsArchive.Files[index].Data;
                                afsArchive.Files[index].Data = xboxData;
                                afsArchive.Files[i].Data = gcData;
                                break;
                            }
                        }
                    }
                } else
                {
                    MessageBox.Show("Please select either PS2 or Xbox option.");
                    return;
                }

                MessageBox.Show("Now pick new FileName to export modified AFS");
                var dialog2 = new Ookii.Dialogs.WinForms.VistaSaveFileDialog();
                if (dialog2.ShowDialog() == DialogResult.Cancel) {
                    return;
                }
                if (dialog2.FileName != "") {
                    File.WriteAllBytes(dialog2.FileName, afsArchive.ToBytes());
                }
                if (changeToPs2)
                    MessageBox.Show("Done - Swapped GC with PS2 voicelines");
                else if (changeToXbox)
                    MessageBox.Show("Done - Swapped GC with Xbox voicelines");
            }
        }
    }
}
