/*
   Copyright 2016-2022 LIPtoH <liptoh.codebase@gmail.com>

   Licensed under the Apache License, Version 2.0 (the "License");
   you may not use this file except in compliance with the License.
   You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
*/
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.ComponentModel;
using System.Windows.Forms;
using System.Reflection;
using Microsoft.Win32;

using TS_SE_Tool.Utilities;

namespace TS_SE_Tool
{
    public partial class FormMain
    {
        //Menu controls
        private void programSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormProgramSettings FormWindow = new FormProgramSettings();
            FormWindow.ShowDialog();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSettings FormWindow = new FormSettings();
            FormWindow.ShowDialog();

            ApplySettings();
            ApplySettingsUI();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //Language
        //tool strip click
        private void toolstripChangeLanguage(object sender, EventArgs e)
        {
            ToolStripItem obj = sender as ToolStripItem;
            string _objname = obj.Name;

            string[] cult = _objname.ToString().Split('_');
            string ButtonCultureInfo = cult[0] + "-" + cult[1];

            ProgSettingsV.Language = ButtonCultureInfo;
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(ButtonCultureInfo);

            ChangeLanguage();
        }

        private void ChangeLanguage()
        {
            try
            {
                if (ProgSettingsV.Language != "Default")
                    Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(ProgSettingsV.Language);//CultureInfo.GetCultureInfo("en-US");
            }
            catch
            {
                IO_Utilities.LogWriter("Wrong language setting format");
            }

            CultureInfo ci = Thread.CurrentThread.CurrentUICulture;

            try
            {
                this.SuspendLayout();

                HelpTranslateFormMethod(this, toolTipMain);
                HelpTranslateMenuStripMethod(menuStripMain);

                HelpTranslatContextMenuStripMethod(contextMenuStripMain);

                this.ResumeLayout();

                LngFileLoader("countries_translate.txt", CountriesLngDict, ProgSettingsV.Language);
                LngFileLoader("cities_translate.txt", CitiesLngDict, ProgSettingsV.Language);
                LngFileLoader("companies_translate.txt", CompaniesLngDict, ProgSettingsV.Language);
                LngFileLoader("cargo_translate.txt", CargoLngDict, ProgSettingsV.Language);
                LngFileLoader("urgency_translate.txt", UrgencyLngDict, ProgSettingsV.Language);
                //LngFileLoader("custom_strings.txt", CustomStringsDict, ProgSettingsV.Language);

                LoadTruckBrandsLng();
                LoadDriverNamesLng();

                AddTranslationToData();
                TranslateComboBoxes();
                CorrectControlsPositions();
            }
            catch
            { }

            //rm.ReleaseAllResources();
        }

        //About
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAboutBox aboutWindow = new FormAboutBox();
            aboutWindow.ShowDialog();
        }

        //How to
        private void localPDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string pdf_path = Directory.GetCurrentDirectory() + @"\HowTo.pdf";

            if (File.Exists(pdf_path))
                Process.Start(pdf_path);
            else
                MessageBox.Show("Manual não encontrado. Tente reparar pela atualização", "HowTo.pdf não encontrado");
        }

        private void youTubeVideoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(Utilities.Web_Utilities.External.linkYoutubeTutorial);
        }

        //Downloads
        private void checkGitHubRelesesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(Utilities.Web_Utilities.External.linkGithubReleases);
        }

        private void checkTMPForumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(Utilities.Web_Utilities.External.linkTMPforum);
        }

        private void checkSCSForumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(Utilities.Web_Utilities.External.linkSCSforum);
        }

        private void latestStableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCheckUpdates FormWindow = new FormCheckUpdates("check");
            FormWindow.ShowDialog();
        }

        //Menu controls End

        //Form methods
        private void ToggleControlsAccess(bool _state)
        {
            //Main Save controls
            buttonMainWriteSave.Enabled = _state;
            buttonMainWriteSave.Visible = _state;

            buttonMainCloseSave.Visible = _state;

            //Main tabs
            foreach (TabPage tp in tabControlMain.TabPages)            
                tp.Enabled = _state;            

            //Profile
            for (int i = 0; i < 6; i++)
            {
                Control[] tmp = this.Controls.Find("profileSkillsPanel" + i.ToString(), true);

                if (tmp[0] != null)
                {
                    Bitmap bgimg = new Bitmap(SkillImgS[i], 64, 64);

                    if (_state)
                        tmp[0].BackgroundImage = bgimg;
                    else
                        tmp[0].BackgroundImage = Graphics_TSSET.ConvertBitmapToGrayscale(bgimg);
                }
            }
        }

        private void ToggleMainControlsAccess(bool _state)
        {
            radioButtonMainGameSwitchETS.Enabled = _state;
            radioButtonMainGameSwitchATS.Enabled = _state;

            checkBoxProfilesAndSavesProfileBackups.Enabled = _state;
            buttonProfilesAndSavesRefreshAll.Enabled = _state;
            buttonProfilesAndSavesEditProfile.Enabled = _state;
            buttonProfilesAndSavesRestoreBackup.Enabled = _state;

            comboBoxRootFolders.Enabled = _state;
            comboBoxProfiles.Enabled = _state;
            comboBoxSaves.Enabled = _state;

            buttonMainDecryptSave.Enabled = _state;
            buttonMainLoadSave.Enabled = _state;

            buttonMainWriteSave.Enabled = _state;

            if (_state)
                CheckSaveControls();
        }

        private void CheckSaveControls()
        {
            // Root
            DataRowView drv = (DataRowView)comboBoxRootFolders.SelectedItem;

            Font loadButtonFont = buttonMainLoadSave.Font;

            // Change Load button properties based on Profile type
            if (drv["ProfileType"].ToString() == "steam")
            {
                //Steam Cloud profiles can be edited; sync may overwrite the edit, so the
                //help text stays visible and loading asks for confirmation (upstream #136).
                buttonMainLoadSave.Enabled = true;
                buttonMainLoadSave.Text = ResourceManagerMain.GetString(buttonMainLoadSave.Name); // Load

                buttonMainLoadSave.Font = new Font(loadButtonFont.FontFamily, 18F, FontStyle.Bold);

                labelHelpText.Visible = true;
                SteamSelectedTimer.Stop();
                SteamSelectedTimer.Enabled = false;
            }
            else
            {
                buttonMainLoadSave.Enabled = true;
                buttonMainLoadSave.Text = ResourceManagerMain.GetString(buttonMainLoadSave.Name); // Load

                buttonMainLoadSave.Font = new Font(loadButtonFont.FontFamily, 18F, FontStyle.Bold);

                labelHelpText.Visible = false;
                SteamSelectedTimer.Stop();
                SteamSelectedTimer.Enabled = false;
            }

            //===
            // Save
            drv = (DataRowView)comboBoxSaves.SelectedItem;

            string savePath = drv["savePath"].ToString() + @"\game.sii",
                   backupPath = drv["savePath"].ToString() + @"\game_backup.sii";

            //===
            // Backup button

            if (File.Exists(backupPath))
                buttonProfilesAndSavesRestoreBackup.Enabled = true;
            else
                buttonProfilesAndSavesRestoreBackup.Enabled = false;

            //===
            // Decode buton
            sbyte saveFileFormat = GetSaveFileFormat(savePath).saveFileFormat;

            if (saveFileFormat == 2 || saveFileFormat == 4)
                buttonMainDecryptSave.Enabled = true;
            else
                buttonMainDecryptSave.Enabled = false;
        }

        //Main part controls
        
        //Game select
        public void ToggleGame_Click(object sender, EventArgs e)
        {
            if (radioButtonMainGameSwitchETS.Checked)
                ToggleGame("ETS2");
            else
                ToggleGame("ATS");

            FillRootFoldersPaths(); // Populate with appropriate root folders
        }

        public void ToggleGame(string _game)
        {
            if (tempSavefileInMemory != null)
            {
                DialogResult result = MessageBox.Show("O save não foi salvo." + Environment.NewLine + "Deseja descartar as alterações e trocar o jogo?", "Trocando de jogo", 
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.No)
                    return;
                else
                {
                    buttonMainDecryptSave.Enabled = true;

                    ToggleControlsAccess(false);
                    SetDefaultValues(false);
                    ClearFormControls(true);
                }
            }

            GameType = _game;
        }

        private void buttonMainAddCustomFolder_Click(object sender, EventArgs e)
        {
            FormAddCustomFolder FormWindow = new FormAddCustomFolder();
            FormWindow.ShowDialog();
        }
        
        //Profile list
        private void buttonRefreshAll_Click(object sender, EventArgs e)
        {
            FillRootFoldersPaths(); // RePopulate root folders
        }

        private void buttonProfilesAndSavesEditProfile_Click(object sender, EventArgs e)
        {
            FormProfileEditor FormWindow = new FormProfileEditor();
            FormWindow.ParentForm = this;

            DialogResult t = FormWindow.ShowDialog();

            if (t != DialogResult.Cancel)
            {
                FillRootFoldersPaths(); // RePopulate root folders
            }
        }
        
        private void buttonProfilesAndSavesRestoreBackup_Click(object sender, EventArgs e)
        {
            //Set variables
            string SiiSavePath = Globals.SelectedSavePath + @"\game.sii", 
                   SiiSavePathBackup = Globals.SelectedSavePath + @"\game_backup.sii";

            //If backups exist
            if (File.Exists(SiiSavePathBackup))
            {
                DialogResult dr = MessageBox.Show("Restaurar a partir do backup vai sobrescrever o save atual." + Environment.NewLine +
                                                  "Escolha: Sim - Sobrescrever | Não - Trocar arquivos | Cancelar - Abortar a restauração.", 
                                                  "Restaurando save a partir do backup", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                //If Cancel - exit Method
                if (dr == DialogResult.Cancel)
                    return;

                //Set variables
                string SiiInfoPath = Globals.SelectedSavePath + @"\info.sii",
                       SiiInfoPathBackup = Globals.SelectedSavePath + @"\info_backup.sii";

                if (dr == DialogResult.No)
                {
                    //Swap
                    SwapFiles(SiiSavePath, SiiSavePathBackup);

                    if (File.Exists(SiiInfoPathBackup))
                        SwapFiles(SiiInfoPath, SiiInfoPathBackup);
                }
                else
                {
                    //Overwrite
                    File.Copy(SiiSavePathBackup, SiiSavePath, true);
                    File.Delete(SiiSavePathBackup);

                    if (File.Exists(SiiInfoPathBackup))
                    {
                        File.Copy(SiiInfoPathBackup, SiiInfoPath, true);
                        File.Delete(SiiInfoPathBackup);
                    }                        
                }

                //Swap Files Function
                void SwapFiles(string _firstFile, string _secondFile)
                {
                    string tmpFile = Directory.GetParent(_firstFile).FullName + "\\tmp";

                    File.Copy(_firstFile, tmpFile, true);
                    File.Copy(_secondFile, _firstFile, true);
                    File.Copy(tmpFile, _secondFile, true);

                    File.Delete(tmpFile);
                }
            }
        }

        //Buttons
        private void buttonDecryptSave_Click(object sender, EventArgs e)
        {
            //Initial State Setup
            SetDefaultValues(false);
            ClearFormControls(true);

            ToggleMainControlsAccess(false);

            //Set variables
            Globals.SelectedSavePath = Globals.SavesHex[comboBoxSaves.SelectedIndex];
            string SiiSavePath = Globals.SelectedSavePath + @"\game.sii";

            //Decrypt
            string[] file = NewDecodeFile(SiiSavePath);

            //Check result
            if (file != null)
            {
                IO_Utilities.LogWriter("Backing up file to: " + Globals.SelectedSavePath + @"\game_backup.sii");

                //Backup
                File.Copy(SiiSavePath, Globals.SelectedSavePath + @"\game_backup.sii", true);

                //Write Decrypted file
                File.WriteAllLines(SiiSavePath, file);

                UpdateStatusBarMessage.ShowStatusMessage(SMStatus.Clear);
            }
            else
                UpdateStatusBarMessage.ShowStatusMessage(SMStatus.Error, "error_could_not_decode_file");

            //Unlock controls
            ToggleMainControlsAccess(true);
            buttonMainDecryptSave.Enabled = false;

            ToggleGame(GameType);

            //GC
            GC.Collect();
            //GC.WaitForPendingFinalizers();
        }

        private void buttonOpenSaveFolder_Click(object sender, EventArgs e)
        {
            //Open Save Folder
            if (Directory.Exists(Globals.SavesHex[comboBoxSaves.SelectedIndex]))
                Process.Start(Globals.SavesHex[comboBoxSaves.SelectedIndex]);
        }

        internal static BackgroundWorker workerLoadSaveFile;
        private void LoadSaveFile_Click(object sender, EventArgs e)
        {
            DataRowView rootRow = comboBoxRootFolders.SelectedItem as DataRowView;

            if (rootRow != null && rootRow["ProfileType"].ToString() == "steam")
            {
                DialogResult steamDR = MessageBox.Show(
                    "Este perfil está salvo na Steam Cloud." + Environment.NewLine + Environment.NewLine +
                    "A Steam pode substituir um save editado pela cópia da nuvem. Antes de salvar as alterações, feche o jogo e " +
                    "desative a Steam Cloud deste perfil nas configurações de perfil do jogo (ou mova o perfil para local)." + Environment.NewLine + Environment.NewLine +
                    "Carregar este save mesmo assim?",
                    "Perfil na Steam Cloud", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (steamDR != DialogResult.Yes)
                    return;
            }

            //Initial State Setup 
            ToggleMainControlsAccess(false);
            ToggleControlsAccess(false);
            ClearFormControls(true);

            SetDefaultValues(false);
            ClearJobData();

            //Load Save file

            //Set variables
            Globals.SelectedSavePath = Globals.SavesHex[comboBoxSaves.SelectedIndex];
            Globals.SelectedSave = Globals.SelectedSavePath.Split(new string[] { "\\" }, StringSplitOptions.None).Last();
            Globals.SelectedSaveName = GetCustomSaveFilename(Globals.SelectedSavePath);

            Globals.SelectedProfilePath = Globals.ProfilesHex[comboBoxProfiles.SelectedIndex];
            Globals.SelectedProfile = Globals.SelectedProfilePath.Split(new string[] { "\\" }, StringSplitOptions.None).Last();
            Globals.SelectedProfileName = Utilities.TextUtilities.FromHexToString(Globals.SelectedProfile);

            //Setup BG worker
            workerLoadSaveFile = new BackgroundWorker();
            workerLoadSaveFile.WorkerReportsProgress = true;

            workerLoadSaveFile.DoWork += LoadSaveFile;
            workerLoadSaveFile.ProgressChanged += worker_ProgressChanged;
            workerLoadSaveFile.RunWorkerCompleted += worker_RunWorkerCompleted;

            //Start BG worker
            workerLoadSaveFile.RunWorkerAsync();
        }

        private void buttonMainCloseSave_Click(object sender, EventArgs e)
        {
            ToggleControlsAccess(false);

            SetDefaultValues(false);

            ClearFormControls(true);

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        private void buttonWriteSave_Click(object sender, EventArgs e)
        {
            if (extraDrivers.Count() > 0 || extraVehicles.Count() > 0)
            {
                DialogResult res = MessageBox.Show("Deseja manter os motoristas e caminhões das garagens vendidas?", "Atenção! Conteúdo será perdido", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    FormGaragesSoldContent testDialog = new FormGaragesSoldContent();
                    testDialog.ShowDialog(this);
                }
            }

            ToggleMainControlsAccess(false);
            ToggleControlsAccess(false);

            //Write

            workerLoadSaveFile = new BackgroundWorker();
            workerLoadSaveFile.WorkerReportsProgress = true;

            workerLoadSaveFile.DoWork += NewWrireSaveFile;
            workerLoadSaveFile.ProgressChanged += worker_ProgressChanged;
            workerLoadSaveFile.RunWorkerCompleted += workerWrite_RunWorkerCompleted;

            workerLoadSaveFile.RunWorkerAsync();
        }

        //Profile and Saves groupbox
        private void checkBoxProfileBackups_CheckedChanged(object sender, EventArgs e)
        {
            comboBoxRootFolders.SelectedIndexChanged -= comboBoxRootFolders_SelectedIndexChanged;

            string sv = comboBoxRootFolders.SelectedValue.ToString();

            FillRootFoldersPaths(); // refresh list as backup entries was deleted\added

            int index = FindByValue(comboBoxRootFolders, sv); // try find previous value

            if (index > -1)
            {
                comboBoxRootFolders.SelectedValue = sv; // if exists - set as selected
                comboBoxRootFolders.SelectedIndexChanged += comboBoxRootFolders_SelectedIndexChanged;
            }
            else
            {
                comboBoxRootFolders.SelectedIndexChanged += comboBoxRootFolders_SelectedIndexChanged;
                comboBoxRootFolders.SelectedIndex = 0; // if not - select first in the list
            }
        }

        //Returns (game home folder, list prefix, profile type) for every existing location.
        private List<Tuple<string, string, string>> FindGameHomeFolders(out string _docError, out string _steamError)
        {
            List<Tuple<string, string, string>> result = new List<Tuple<string, string, string>>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string gameFolder = dictionaryProfiles[GameType].TrimStart('\\');

            void addHome(string _path, string _prefix, string _type)
            {
                try
                {
                    if (string.IsNullOrEmpty(_path) || !Directory.Exists(_path))
                        return;

                    string full = Path.GetFullPath(_path).TrimEnd('\\');

                    if (seen.Add(full))
                        result.Add(new Tuple<string, string, string>(full, _prefix, _type));
                }
                catch
                { }
            }

            //Documents, including OneDrive redirection
            List<string> documents = new List<string>
            {
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "OneDrive", "Documents")
            };

            foreach (string variable in new[] { "OneDrive", "OneDriveConsumer", "OneDriveCommercial" })
            {
                string oneDrive = Environment.GetEnvironmentVariable(variable);

                if (!string.IsNullOrEmpty(oneDrive))
                    documents.Add(Path.Combine(oneDrive, "Documents"));
            }

            foreach (string document in documents.Where(x => !string.IsNullOrEmpty(x)))
            {
                bool oneDriveDocuments = document.IndexOf("OneDrive", StringComparison.OrdinalIgnoreCase) >= 0;
                addHome(Path.Combine(document, gameFolder), oneDriveDocuments ? "[L OneDrive]" : "[L]", "local");
            }

            int localCount = result.Count;
            _docError = localCount == 0 ? "A pasta do jogo " + GameType + " em \"Meus documentos\" não existe." : "";

            //Steam Cloud: every account of every Steam install
            List<string> steamRoots = new List<string>();

            void addSteamRoot(object _value)
            {
                string value = _value as string;

                if (!string.IsNullOrEmpty(value))
                    steamRoots.Add(value.Replace('/', '\\'));
            }

            try { addSteamRoot(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null)); } catch { }
            try { addSteamRoot(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam", "InstallPath", null)); } catch { }
            try { addSteamRoot(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath", null)); } catch { }

            string programFilesX86 = Environment.GetEnvironmentVariable("ProgramFiles(x86)");

            if (!string.IsNullOrEmpty(programFilesX86))
                steamRoots.Add(Path.Combine(programFilesX86, "Steam"));

            string gameID = GameType == "ETS2" ? "227300" : "270880";

            List<string> steamHomes = new List<string>();

            foreach (string steamRoot in steamRoots.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    string userdata = Path.Combine(steamRoot, "userdata");

                    if (!Directory.Exists(userdata))
                        continue;

                    foreach (string userDir in Directory.GetDirectories(userdata).OrderByDescending(f => new DirectoryInfo(f).LastWriteTime))
                    {
                        if (!Path.GetFileName(userDir).All(Char.IsDigit))
                            continue;

                        string remote = Path.Combine(userDir, gameID, "remote");

                        if (Directory.Exists(remote))
                            steamHomes.Add(remote);
                    }
                }
                catch
                { }
            }

            foreach (string remote in steamHomes)
            {
                //with several Steam accounts show which one a folder belongs to
                string accountID = Directory.GetParent(Directory.GetParent(remote).FullName).Name;
                addHome(remote, steamHomes.Count > 1 ? "[S " + accountID + "]" : "[S]", "steam");
            }

            if (steamRoots.Count == 0)
                _steamError = "Não foi possível detectar a pasta de instalação da Steam.";
            else if (result.Count == localCount)
                _steamError = "A pasta do jogo " + GameType + " na Steam não existe.";
            else
                _steamError = "";

            return result;
        }

        public void FillRootFoldersPaths()
        {
            try
            {
                string SteamError = "", MyDocError = "";

                //Every place the game can keep its home folder: Documents (also when it is
                //redirected to OneDrive) and every Steam account's cloud folder in every
                //Steam install. Before, only the most recently used Steam account was read,
                //so profiles of other accounts were missing (upstream #74, #99, #101, #131, #135).
                //Search locations follow TruckCraft's discovery (Apache-2.0, github.com/chrissts/TruckCraft).
                List<Tuple<string, string, string>> gameHomes = FindGameHomeFolders(out MyDocError, out SteamError);

                bool MyDocFolderExist = gameHomes.Any(x => x.Item3 == "local");
                bool SteamFolderExist = gameHomes.Any(x => x.Item3 == "steam");

                if (!SteamFolderExist && SteamError != "")
                    IO_Utilities.LogWriter(SteamError);

                if (!MyDocFolderExist && MyDocError != "")
                    IO_Utilities.LogWriter(MyDocError);

                //Setup combobox DataTable
                DataTable combDT = new DataTable();
                DataColumn dc = new DataColumn("ProfileID", typeof(string));
                combDT.Columns.Add(dc);

                dc = new DataColumn("ProfileName", typeof(string));
                combDT.Columns.Add(dc);

                dc = new DataColumn("ProfileType", typeof(string));
                combDT.Columns.Add(dc);

                //Collect Root folders
                List<string> tempList = new List<string>();

                // Standart folders
                foreach (Tuple<string, string, string> home in gameHomes)
                {
                    string homePath = home.Item1, prefix = home.Item2, type = home.Item3;

                    if (checkBoxProfilesAndSavesProfileBackups.Checked)
                    {
                        //If backups selected
                        foreach (string folder in Directory.GetDirectories(homePath))
                        {
                            if (Path.GetFileName(folder).StartsWith("profiles"))
                            {
                                if (Directory.GetDirectories(folder).Count() > 0)
                                {
                                    combDT.Rows.Add(folder, prefix + " " + Path.GetFileName(folder), type);
                                    tempList.Add(folder);
                                }
                            }
                        }
                    }
                    else
                    {
                        //Without backups
                        string folder = Path.Combine(homePath, "profiles");

                        if (Directory.Exists(folder) && Directory.GetDirectories(folder).Count() > 0)
                        {
                            combDT.Rows.Add(folder, prefix + " profiles", type);
                            tempList.Add(folder);
                        }
                    }
                }

                // Custom folders
                int cpIndex = 0;
                if (ProgSettingsV.CustomPaths.Keys.Contains(GameType))
                    foreach (string CustPath in ProgSettingsV.CustomPaths[GameType])
                    {
                        cpIndex++;
                        if (Directory.Exists(CustPath))
                        {
                            if (Directory.Exists(CustPath + @"\profiles"))
                            {
                                combDT.Rows.Add(CustPath + @"\profiles", "[C] Pasta personalizada " + cpIndex.ToString(), "custom");
                                tempList.Add(CustPath + @"\profiles");
                            }
                            else
                            {
                                combDT.Rows.Add(CustPath, "[C] Pasta personalizada " + cpIndex.ToString(), "custom");
                                tempList.Add(CustPath);
                            }
                        }
                    }

                if (!MyDocFolderExist && !SteamFolderExist)
                {
                    IO_Utilities.LogWriter("Standart Save folders does not exist for this game - " + GameType + "." + Environment.NewLine + MyDocError + " " + SteamError + Environment.NewLine +
                        "Check installation. Start game first (Steam).");
                }

                //Save Root paths
                Globals.ProfilesPaths = tempList.ToArray();

                //Populate combobox
                comboBoxRootFolders.ValueMember = "ProfileID";
                comboBoxRootFolders.DisplayMember = "ProfileName";

                comboBoxRootFolders.DataSource = combDT;

                if (comboBoxRootFolders.Items.Count > 0)
                {
                    comboBoxRootFolders.Enabled = true;
                }
                else
                {
                    comboBoxRootFolders.SelectedIndex = -1;
                    comboBoxRootFolders.Enabled = false;

                    comboBoxProfiles.Enabled = false;
                    comboBoxSaves.Enabled = false;

                    //A modal box here opened while the splash screen was still in front, so it
                    //could end up hidden and the tool looked frozen / only ran in the background
                    //(upstream #74, #99, #110, #135, #139). Report it in the status bar instead.
                    IO_Utilities.LogWriter("Standart Save folders does not exist for this game - " + GameType + "." + Environment.NewLine +
                                    MyDocError + Environment.NewLine + SteamError);

                    UpdateStatusBarMessage.ShowStatusMessage(SMStatus.Error, "message_Nenhum perfil de " + GameType +
                        " encontrado. Abra o jogo uma vez e clique em Atualizar, ou adicione uma pasta personalizada.");
                }
            }
            catch
            {
                IO_Utilities.ErrorLogWriter("Populating Root Profiles failed");
            }
        }

        private void comboBoxRootFolders_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!Directory.Exists(Globals.ProfilesPaths[comboBoxRootFolders.SelectedIndex]))
                return;

            // Disable save\profile control buttons
            buttonProfilesAndSavesEditProfile.Enabled = false;
            buttonMainDecryptSave.Enabled = false;
            buttonProfilesAndSavesOpenSaveFolder.Enabled = false;
            buttonMainLoadSave.Enabled = false;

            FillProfiles(); // Populate Profiles list

        }

        private void comboBoxRootFolders_DropDown(object sender, EventArgs e)
        {
            comboBoxRootFolders.SelectedIndexChanged -= comboBoxRootFolders_SelectedIndexChanged;

            string sv = comboBoxRootFolders.SelectedValue.ToString(); //save selected value

            FillRootFoldersPaths(); // refresh list in case entries was deleted\added

            int index = FindByValue(comboBoxRootFolders, sv); // try find previous value

            if (index > -1)
            {
                comboBoxRootFolders.SelectedValue = sv; // if exists - set as selected
                comboBoxRootFolders.SelectedIndexChanged += comboBoxRootFolders_SelectedIndexChanged;
            }
            else
            {
                comboBoxRootFolders.SelectedIndexChanged += comboBoxRootFolders_SelectedIndexChanged;
                comboBoxRootFolders.SelectedIndex = 0; // if not - select first in the list
            }
        }

        public void FillProfiles()
        {
            try
            {
                if (!Directory.Exists(Globals.ProfilesPaths[comboBoxRootFolders.SelectedIndex]))
                {
                    FillRootFoldersPaths();
                    return;
                }

                string ProfileName = "", 
                       SelectedFolder = comboBoxRootFolders.SelectedValue.ToString();                

                //Setup combobox DataTable
                DataTable combDT = new DataTable();
                DataColumn dc = new DataColumn("ProfilePath", typeof(string));
                combDT.Columns.Add(dc);

                dc = new DataColumn("ProfileName", typeof(string));
                combDT.Columns.Add(dc);

                DataColumn dcDisplay = new DataColumn("DisplayMember");
                dcDisplay.Expression = string.Format("IIF(ProfilePath <> 'null', {1}, '-- not found --')", "ProfilePath", "ProfileName");
                combDT.Columns.Add(dcDisplay);

                //Filter Profile folders
                Globals.ProfilesHex = Directory.GetDirectories(SelectedFolder).OrderByDescending(f => new FileInfo(f).LastWriteTime).ToList();

                if (Globals.ProfilesHex.Count > 0)
                {
                    List<string> NewProfileHex = new List<string>();

                    foreach (string profilePath in Globals.ProfilesHex)
                    {
                        string profileFolder = profilePath.Substring(profilePath.LastIndexOf(@"\") + 1);

                        if (!profileFolder.Contains(" ") && Directory.Exists(profilePath + @"\save"))
                        {
                            ProfileName = Utilities.TextUtilities.FromHexToString(Path.GetFileName(profilePath));

                            if (ProfileName != null)
                            {
                                combDT.Rows.Add(profilePath, ProfileName);
                                NewProfileHex.Add(profilePath);
                            }
                        }
                    }

                    Globals.ProfilesHex = NewProfileHex;

                    //
                    if (combDT.Rows.Count > 0)
                    {
                        comboBoxProfiles.Enabled = true;

                        buttonProfilesAndSavesEditProfile.Enabled = true;

                        UpdateStatusBarMessage.ShowStatusMessage(SMStatus.Clear);
                    }
                    else
                    {
                        combDT.Rows.Add("null");

                        comboBoxProfiles.Enabled = false;
                        comboBoxSaves.Enabled = false;

                        buttonProfilesAndSavesEditProfile.Enabled = false;

                        UpdateStatusBarMessage.ShowStatusMessage(SMStatus.Error, "error_Nenhum save válido foi encontrado");
                    }

                    comboBoxProfiles.ValueMember = "ProfilePath";
                    comboBoxProfiles.DisplayMember = "DisplayMember";

                    comboBoxProfiles.DataSource = combDT;
                }
                else
                {
                    comboBoxProfiles.Enabled = false;
                    comboBoxSaves.Enabled = false;

                    buttonProfilesAndSavesOpenSaveFolder.Enabled = false;
                    buttonMainDecryptSave.Enabled = false;

                    MessageBox.Show("Selecione outra pasta", "Nenhum perfil válido encontrado");
                }
            }
            catch
            {
                IO_Utilities.ErrorLogWriter("Populating Profiles list failed");
            }
        }

        private void comboBoxProfiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Globals.ProfilesHex.Count != 0)
            {
                try
                {
                    string AvatarPath = Globals.ProfilesHex[comboBoxProfiles.SelectedIndex] + @"\avatar.png";

                    if (File.Exists(AvatarPath))
                    {
                        Bitmap SourceImg = new Bitmap(AvatarPath);
                        Rectangle AvatarArea = new Rectangle(0, 0, 95, 95);
                        Bitmap CroppedImg = SourceImg.Clone(AvatarArea, SourceImg.PixelFormat);

                        pictureBoxProfileAvatar.Image = CroppedImg;
                    }
                    else
                    {
                        pictureBoxProfileAvatar.Image = MainIcons[0]; // placeholder icon
                    }
                }
                catch
                {
                    pictureBoxProfileAvatar.Image = MainIcons[0]; // placeholder icon
                }

                try
                {
                    //Read profile data
                    LoadProfileDataFile(Globals.ProfilesHex[comboBoxProfiles.SelectedIndex] + @"\profile.sii"); // Profile file path

                    //Add tooltip to Avatar
                    toolTipMain.SetToolTip(pictureBoxProfileAvatar, MainSaveFileProfileData.getProfileSummary(PlayerLevelNames)); // Profile stats
                }
                catch
                { }
            }
            else
            {
                pictureBoxProfileAvatar.Image = null; 
                //Add tooltip to Avatar
                toolTipMain.SetToolTip(pictureBoxProfileAvatar, "");
            }

            if (comboBoxProfiles.SelectedIndex > -1)
                FillProfileSaves(); // Populate Save folders list
        }

        private void comboBoxProfiles_DropDown(object sender, EventArgs e)
        {
            comboBoxProfiles.SelectedIndexChanged -= comboBoxProfiles_SelectedIndexChanged; // remove event to prevent unnecessary refreshing

            string sv = comboBoxProfiles.SelectedValue.ToString(); //save selected value

            FillProfiles(); // refresh list in case entries was deleted\added

            int index = FindByValue(comboBoxProfiles, sv); // try find previous value

            if (index > -1)
            {
                comboBoxProfiles.SelectedValue = sv; // if exists - set as selected
                comboBoxProfiles.SelectedIndexChanged += comboBoxProfiles_SelectedIndexChanged; // restore event
            }    
            else
            {
                comboBoxProfiles.SelectedIndexChanged += comboBoxProfiles_SelectedIndexChanged; // restore event
                comboBoxProfiles.SelectedIndex = 0; // if not - select first in the list
            }
        }

        public void FillProfileSaves()
        {
            try
            {
                if (Globals.ProfilesHex.Count != 0 && !Directory.Exists(Globals.ProfilesHex[comboBoxProfiles.SelectedIndex]))
                {
                    FillProfiles();
                    return;
                }

                Globals.SavesHex = new string[0];

                if (Globals.ProfilesHex.Count != 0)
                {
                    string SelectedSaveFolder = Globals.ProfilesHex[comboBoxProfiles.SelectedIndex] + @"\save";

                    if (Directory.Exists(SelectedSaveFolder))                    
                        Globals.SavesHex = Directory.GetDirectories(SelectedSaveFolder).OrderByDescending(f => new FileInfo(f).LastWriteTime).ToArray();                    
                    else                    
                        Globals.SavesHex = new string[0];                    
                }

                //Setup combobox DataTable
                DataTable combDT = new DataTable();
                DataColumn dc = new DataColumn("savePath", typeof(string));
                combDT.Columns.Add(dc);

                dc = new DataColumn("saveName", typeof(string));
                combDT.Columns.Add(dc);

                DataColumn dcDisplay = new DataColumn("DisplayMember");
                dcDisplay.Expression = string.Format("IIF(savePath <> 'null', {1}, '-- not found --')", "savePath", "saveName");
                combDT.Columns.Add(dcDisplay);

                //if save folder contains any folders
                if (Globals.SavesHex.Length > 0)
                {
                    bool NotANumber = false;

                    //Check if any of the initial folders is a valid save folder
                    foreach (string saveFolder in Globals.SavesHex)
                    {
                        if (!File.Exists(saveFolder + @"\game.sii") || !File.Exists(saveFolder + @"\info.sii"))
                            continue; //if folder does not contains essential files - skip it

                        string[] folders = saveFolder.Split(new string[] { "\\" }, StringSplitOptions.None);

                        if (folders.Last().Contains(' '))
                        {
                            string tmpName = GetCustomSaveFilename(saveFolder);

                            if (tmpName != "")
                                combDT.Rows.Add(saveFolder, tmpName);
                            else
                                combDT.Rows.Add(saveFolder, "NoName ( " + folders.Last() + " )");
                        }
                        else
                        {
                            foreach (char c in folders.Last())
                            {
                                if (c < '0' || c > '9')
                                {
                                    NotANumber = true;
                                    break;
                                }
                            }

                            if (NotANumber)
                            {
                                string[] namearr = folders.Last().Split(new char[] { '_' });
                                string ProfileName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(namearr[0]);

                                for (int i = 1; i < namearr.Length; i++)
                                {
                                    ProfileName += " " + namearr[i];
                                }

                                combDT.Rows.Add(saveFolder, "- " + ProfileName + " -");
                            }
                            else
                            {
                                string tmpName = GetCustomSaveFilename(saveFolder);

                                if (tmpName != "")
                                    combDT.Rows.Add(saveFolder, tmpName);
                                else
                                    combDT.Rows.Add(saveFolder, "NoName ( " + folders.Last() + " )");
                            }

                            NotANumber = false;
                        }

                    }

                    //Check if save folders was found
                    if (combDT.Rows.Count > 0)
                    {
                        comboBoxSaves.Enabled = true;
                        buttonProfilesAndSavesOpenSaveFolder.Enabled = true;
                        buttonMainDecryptSave.Enabled = true;

                        UpdateStatusBarMessage.ShowStatusMessage(SMStatus.Clear);
                    }
                    else
                    {
                        combDT.Rows.Add("null"); //Add fake item to indicate zero saves found

                        comboBoxSaves.Enabled = false;
                        buttonProfilesAndSavesOpenSaveFolder.Enabled = false;
                        buttonMainDecryptSave.Enabled = false;
                        buttonMainLoadSave.Enabled = false;

                        UpdateStatusBarMessage.ShowStatusMessage(SMStatus.Error, "error_Nenhum save válido foi encontrado");
                    }

                    comboBoxSaves.ValueMember = "savePath";
                    comboBoxSaves.DisplayMember = "DisplayMember";

                    comboBoxSaves.DataSource = combDT;
                }
                else //if zero folders found in "save" folder
                {                    
                    combDT.Rows.Add("null"); //Add fake item to indicate zero saves found

                    comboBoxSaves.ValueMember = "savePath";
                    comboBoxSaves.DisplayMember = "DisplayMember";

                    comboBoxSaves.DataSource = combDT;

                    //Visuals
                    comboBoxSaves.Enabled = false;
                    buttonProfilesAndSavesOpenSaveFolder.Enabled = false;
                    buttonMainDecryptSave.Enabled = false;
                    buttonMainLoadSave.Enabled = false;

                    UpdateStatusBarMessage.ShowStatusMessage(SMStatus.Error, "error_Nenhuma pasta de saves encontrada");
                }
            }
            catch
            {
                IO_Utilities.ErrorLogWriter("Populating Saves list failed");
            }
        }

        private void comboBoxSaves_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Update save path
            Globals.SelectedSavePath = Globals.SavesHex[comboBoxSaves.SelectedIndex];
            Globals.SelectedSave = Globals.SelectedSavePath.Split(new string[] { "\\" }, StringSplitOptions.None).Last();
            Globals.SelectedSaveName = GetCustomSaveFilename(Globals.SelectedSavePath);

            // Update Profile path
            Globals.SelectedProfilePath = Globals.ProfilesHex[comboBoxProfiles.SelectedIndex];
            Globals.SelectedProfile = Globals.SelectedProfilePath.Split(new string[] { "\\" }, StringSplitOptions.None).Last();
            Globals.SelectedProfileName = Utilities.TextUtilities.FromHexToString(Globals.SelectedProfile);

            CheckSaveControls();
        }

        private void comboBoxSaves_DropDown(object sender, EventArgs e)
        {
            comboBoxSaves.SelectedIndexChanged -= new EventHandler(comboBoxSaves_SelectedIndexChanged);

            string sv = comboBoxSaves.SelectedValue.ToString(); //save selected value

            FillProfileSaves(); // refresh list in case entries was deleted\added

            int index = FindByValue(comboBoxSaves, sv); // try find previous value

            if (index > -1)
            {
                comboBoxSaves.SelectedValue = sv; // if exists - set as selected
                comboBoxSaves.SelectedIndexChanged += new EventHandler(comboBoxSaves_SelectedIndexChanged);
            }
            else
            {
                comboBoxSaves.SelectedIndexChanged += new EventHandler(comboBoxSaves_SelectedIndexChanged);
                comboBoxSaves.SelectedIndex = 0; // if not - select first in the list
            }
        }
        //end Profile and Saves groupbox
        //end Main part controls
    }
}