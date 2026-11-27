using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MessageBox = System.Windows.Forms.MessageBox;

namespace ChessTournamentPairing2
{
    public partial class FormOne : Form
    {
        private const string SpreadsheetId = "1gphwXcyFOxSZRWeUbXl_XJRGva9FiTzgBBu-mJJNXOQ";
        // Подключаем наши выделенные сервисы
        private readonly GoogleSheetsService _sheetsService = new GoogleSheetsService(SpreadsheetId);
        private readonly PairingEngine _pairingEngine = new PairingEngine();
        private readonly FileManagerService _fileService = new FileManagerService();

        private string currentSelectedSheet = "Лист1";
        private string selectedTournamentSystem = "Швейцарская система";
        private string selectedRoundMode = "Жеребьевка 1-го тура";

        private List<Player> players = new List<Player>();
        private List<Matchup> currentRoundPairings = new List<Matchup>();

        private ToolStripComboBox tsCmbSheetsInsideDrop = new ToolStripComboBox();
        private ContextMenuStrip searchResultsMenu = new ContextMenuStrip();
        private Dictionary<string, Action> searchableCommands = new Dictionary<string, Action>();

        private int currentRound = 1;
        private int printLineIndex = 0;
        private int lastSelectedSheetIndex = 0;
        private bool isRevertingSheet = false;

        public bool IsReturningToMenu { get; private set; } = false;
        public FormOne()
        {
            InitializeComponent();
            InitializeSearch();
            // Настройка ToolStripComboBox и помещение его внутрь DropDownButton
            tsCmbSheetsInsideDrop.Name = "tsCmbSheetsInsideDrop";
            tsCmbSheetsInsideDrop.DropDownStyle = ComboBoxStyle.DropDownList;
            tsCmbSheetsInsideDrop.AutoSize = false;
            tsCmbSheetsInsideDrop.Width = 180; // Задаем комфортную ширину выпадающего списка
            tsCmbSheetsInsideDrop.SelectedIndexChanged += TsCmbSheetsInsideDrop_SelectedIndexChanged;

            // Добавляем его как элемент выпадающего меню кнопки tsDropSheets
            tsDropSheets.DropDownItems.Clear();
            tsDropSheets.DropDownItems.Add(tsCmbSheetsInsideDrop);
            ToolStripMenuItem refreshSheetsItem = new ToolStripMenuItem("↻ Обновить список листов");
            refreshSheetsItem.Click += (s, args) => LoadSheetsNames();
            tsDropSheets.DropDownItems.Add(new ToolStripSeparator());
            tsDropSheets.DropDownItems.Add(refreshSheetsItem);
            // Обязательно привязываем событие открытия меню прямо здесь!
            tsDropSheets.DropDownOpening += tsDropSheets_DropDownOpening;

            // Загружаем список листов сразу при старте формы
            LoadSheetsNames();
        }

        //public enum Color { white, black }
       
        private void InitializeSearch()
        {
            searchResultsMenu.AutoClose = false;
            searchableCommands = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase)
        {
            { "Загрузить игроков", () => btnLoadPlayers_Click(this, EventArgs.Empty) },
            { "Провести жеребьевку (1-й тур)", () => {menuRound1_Click(this, EventArgs.Empty); btnGeneratePairings_Click(this, EventArgs.Empty); } },
            { "Следующий тур (Симуляция + пары)", () => { menuRoundNext_Click(this, EventArgs.Empty); tsSplitParings_ButtonClick_1(this, EventArgs.Empty); } },
            { "Выбрать Швейцарскую систему", () => menuSwiss_Click(this, EventArgs.Empty) },
            { "Выбрать Круговую систему", () => menuRoundRobin_Click(this, EventArgs.Empty) },
            { "Открыть сохраненный файл (TXT / CSV)", () => openToolStripButton_Click(this, EventArgs.Empty) },
            { "Экспорт / Сохранить пары в файл", () => btnExportPairings_Click(this, EventArgs.Empty) },
            { "Печать посадочных листов", () => printToolStripButton_Click(this, EventArgs.Empty) },
            { "Открыть папку с турнирами", () => menuOpenFolder_Click(this, EventArgs.Empty) },
            { "Сбросить турнир", () => btnResetTournament_Click(this, EventArgs.Empty) },
            { "Назад в главное меню", () => btnBackToMenu_Click(this, EventArgs.Empty) },
            { "Справка и инструкция", () => helpToolStripButton_Click(this, EventArgs.Empty) }
        };

            // Очистка подсказки при клике в поле поиска
            tsTxtSearch.Enter += (s, e) =>
            {
                if (tsTxtSearch.Text == "🔍 Поиск (Ctrl+F)...")
                {
                    tsTxtSearch.Text = "";
                    tsTxtSearch.ForeColor = System.Drawing.Color.Black;
                }
            };

            // Возврат подсказки, если поле оставили пустым
            tsTxtSearch.Leave += async (s, e) =>
            {
                await System.Threading.Tasks.Task.Delay(150); // Даем время сработать клику по пункту меню
                searchResultsMenu.Close();

                if (string.IsNullOrWhiteSpace(tsTxtSearch.Text))
                {
                    tsTxtSearch.Text = "🔍 Поиск (Ctrl+F)...";
                    tsTxtSearch.ForeColor = System.Drawing.Color.Gray;
                }
            };

            // Поиск при каждом нажатии клавиши
            tsTxtSearch.TextChanged += TsTxtSearch_TextChanged;

            // 1. Включаем перехват клавиш на уровне всей формы
            this.KeyPreview = true;

            // 2. Отслеживаем комбинацию Ctrl + F
            this.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.F)
                {
                    tsTxtSearch.Focus(); // Переводим курсор в строку поиска на ToolStrip

                    // Если там сейчас текст-подсказка, очищаем его для быстрого ввода
                    if (tsTxtSearch.Text == "🔍 Поиск (Ctrl+F)...")
                    {
                        tsTxtSearch.Text = "";
                        tsTxtSearch.ForeColor = System.Drawing.Color.Black;
                    }
                    else
                    {
                        // Если уже был введен прошлый запрос — выделяем его весь, чтобы сразу печатать новый
                        tsTxtSearch.SelectAll();
                    }

                    e.Handled = true;
                    e.SuppressKeyPress = true; // Убирает системный звуковой сигнал Windows при нажатии комбинации
                }
            };
        }

        private void TsTxtSearch_TextChanged(object? sender, EventArgs e)
        {
            string query = tsTxtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query) || query == "🔍 Поиск (Ctrl+F)...")
            {
                searchResultsMenu.Close();
                return;
            }

            searchResultsMenu.Items.Clear();

            // Ищем совпадения по названию команды
            var matches = searchableCommands.Where(c => c.Key.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var match in matches)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(match.Key);
                item.Click += (s, args) =>
                {
                    tsTxtSearch.Text = "";
                    match.Value.Invoke(); // Выполняем найденное действие!
                };
                searchResultsMenu.Items.Add(item);
            }

            if (searchResultsMenu.Items.Count > 0 && tsTxtSearch.Control != null)
            {
                // Показываем меню, только если оно еще не открыто, чтобы не сбивать курсор при каждом символе
                if (!searchResultsMenu.Visible)
                {
                    searchResultsMenu.Show(tsTxtSearch.Control, new System.Drawing.Point(0, tsTxtSearch.Height));
                }

                // Возвращаем фокус и ставим курсор строго в КОНЕЦ текста (убираем синее выделение)
                tsTxtSearch.Focus();
                if (tsTxtSearch.Control is TextBox tb)
                {
                    tb.SelectionStart = tb.Text.Length;
                    tb.SelectionLength = 0;
                }
            }
            else
            {
                searchResultsMenu.Close();
            }
        }

        private void LoadSheetsNames()
        {
            try
            {
                var sheets = _sheetsService.GetSheetNames();
                isRevertingSheet = true;
                tsCmbSheetsInsideDrop.Items.Clear();
                foreach (var title in sheets) tsCmbSheetsInsideDrop.Items.Add(title);

                // Выбираем текущий лист или самый первый по умолчанию
                if (tsCmbSheetsInsideDrop.Items.Contains(currentSelectedSheet))
                {
                    tsCmbSheetsInsideDrop.SelectedItem = currentSelectedSheet;
                }
                else if (tsCmbSheetsInsideDrop.Items.Count > 0)
                {
                    tsCmbSheetsInsideDrop.SelectedIndex = 0;
                    currentSelectedSheet = tsCmbSheetsInsideDrop.SelectedItem?.ToString() ?? "Лист1";
                }

                lastSelectedSheetIndex = tsCmbSheetsInsideDrop.SelectedIndex;
                tsDropSheets.Text = $"Лист: {currentSelectedSheet}";
                isRevertingSheet = false;
            }
            catch (Exception ex)
            {
                isRevertingSheet = false;
                MessageBox.Show($"Не удалось загрузить список листов турниров: {ex.Message}");
            }
        }
        // Автообновление списка листов при открытии меню
        private void tsDropSheets_DropDownOpening(object? sender, EventArgs e)
        {
            if (tsCmbSheetsInsideDrop.Items.Count == 0) LoadSheetsNames();

        }

        // Событие выбора листа внутри ComboBox, находящегося в DropDownButton
        private void TsCmbSheetsInsideDrop_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (isRevertingSheet || tsCmbSheetsInsideDrop.SelectedItem == null) return;

            bool isTournamentActive = players.Count > 0 || currentRoundPairings.Count > 0;

            if (isTournamentActive && tsCmbSheetsInsideDrop.SelectedIndex != lastSelectedSheetIndex)
            {
                DialogResult result = MessageBox.Show(
                    "В текущем листе уже загружены игроки или составлены пары. При переключении прогресс будет сброшен. Продолжить?",
                    "Подтверждение смены турнира",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Cancel)
                {
                    isRevertingSheet = true;
                    tsCmbSheetsInsideDrop.SelectedIndex = lastSelectedSheetIndex;
                    isRevertingSheet = false;
                    return;
                }
            }

            lastSelectedSheetIndex = tsCmbSheetsInsideDrop.SelectedIndex;
            currentSelectedSheet = tsCmbSheetsInsideDrop.SelectedItem.ToString() ?? "Лист1";

            // Обновляем текст на самой кнопке DropDownButton и закрываем выпадающее меню
            tsDropSheets.Text = $"Лист: {currentSelectedSheet}";
            tsDropSheets.HideDropDown();

            // Очищаем рабочую область под новый лист
            players.Clear();
            currentRoundPairings.Clear();
            currentRound = 1;
            lstPairings.Items.Clear();
            dgvPlayers.DataSource = null;

            lblStatus.Text = $"Выбран лист: {currentSelectedSheet}. Нажмите «Загрузить игроков».";
        }

        // Кнопка: Загрузить участников из Google Таблицы
#pragma warning disable IDE1006 // Стили именования
        private void btnLoadPlayers_Click(object sender, EventArgs e)
        {
            try
            {
                pbStatus.Visible = true;
                pbStatus.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = $"Загрузка данных из «{currentSelectedSheet}»...";
                Application.DoEvents();
                // 1. Указываем путь к JSON-файлу ключа сервисного аккаунта


                players = _sheetsService.LoadPlayers(currentSelectedSheet);
                currentRound = 1;
                if (players.Count > 0)
                {
                    lblStatus.Text = $"Лист: {currentSelectedSheet} | Тур 1 | Участников: {players.Count}";
                    dgvPlayers.DataSource = null;
                    dgvPlayers.DataSource = players;
                }
                else
                {
                    lblStatus.Text = "Данные в выбранном листе не найдены.";
                    MessageBox.Show("Данные в таблице не найдены.");
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка при загрузке данных.";
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
            }
            finally
            {
                pbStatus.Style = ProgressBarStyle.Blocks;
                pbStatus.Value = 100;
                pbStatus.Visible = false;
            }
        }
       
        // Кнопка: Провести жеребьевку (Связана с выбором в ComboBox)
        private void btnGeneratePairings_Click(object sender, EventArgs e)
        {
            if (players.Count < 2)
            {
                MessageBox.Show("Недостаточно игроков для жеребьевки.");
                //MessageBox.Show($"Количество элементов в списке: {cmbTournamentSystem.Items.Count}");
                return;
            }

            currentRoundPairings = _pairingEngine.GeneratePairings(players, selectedTournamentSystem, selectedRoundMode, currentRound, out string warning);
            if (!string.IsNullOrEmpty(warning)) MessageBox.Show(warning);
            lstPairings.Items.Clear();

            // Проверяем, какая система выбрана в ComboBox
             string selectedSystem = selectedTournamentSystem?.ToString() ?? "Швейцарская система";
             string selectedRoundType = selectedRoundMode?.ToString() ?? "Жеребьевка 1-го тура";
            var pairings = currentRoundPairings;

            switch (selectedSystem)
            {
                case "Швейцарская система":
                    _pairingEngine.RunSwissPairing(players, selectedRoundType, currentRound, pairings, out string warningMessage_1);
                    break;
                case "Круговая система (Round-robin)":
                    _pairingEngine.RunRoundRobinPairing(players, currentRound, pairings, out string warningMessage_2);
                    break;
                case " ":
                    break;

            }

            // Вывод результатов в интерфейс
            lblStatus.Text = $"Жеребьевка завершена ({selectedSystem}). {selectedRoundType}";

            foreach (var match in currentRoundPairings)
            {
                if (match.IsByeMatch)
                {
                    lstPairings.Items.Add($"Игрок {match.White.Name} получает +1 очко (BYE)");
                }
                else
                {
                    lstPairings.Items.Add($"[Б] {match.White.Name} ({match.White.Points}) vs [Ч] {match.Black.Name} ({match.Black.Points})");
                }
            }
        }

        // КНОПКА: Симуляция результатов текущего тура (для перехода к следующему туру жеребьевки)
        // Добавьте эту кнопку на форму, чтобы протестировать Тур 2, Тур 3 и т.д.
        private void btnSimulateResults_Click(object sender, EventArgs e)
        {
            if (currentRoundPairings.Count == 0)
            {
                MessageBox.Show("Сначала проведите жеребьевку текущего тура!");
                return;
            }
            _pairingEngine.SimulateResults(players, currentRoundPairings);
            currentRound++;
            lblStatus.Text = $"Тур {currentRound}. Очки обновлены. Можно запускать следующую жеребьевку!";
            // Обновляем таблицу участников на экране, чтобы видеть новые очки
            dgvPlayers.DataSource = null;
            dgvPlayers.DataSource = players.OrderByDescending(p => p.Points).ToList();
            currentRoundPairings.Clear();
        }

        // Метод новой кнопки "Назад в меню"
        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            IsReturningToMenu = true;
            this.Close(); // Закрываем форму, что автоматически вызовет событие FormClosed в StartWindow
        }

        private void ResetTournamentData()
        {
            players.Clear();
            currentRoundPairings.Clear();
            currentRound = 1;

            if (tsCmbSheetsInsideDrop.Items.Count > 0)
            {
                isRevertingSheet = true;
                tsCmbSheetsInsideDrop.SelectedIndex = 0;
                lastSelectedSheetIndex = 0;
                currentSelectedSheet = tsCmbSheetsInsideDrop.SelectedItem?.ToString() ?? "Лист1";
                tsDropSheets.Text = $"Лист: {currentSelectedSheet}";
                isRevertingSheet = false;
            }
            // Сбрасываем текст и галочки на кнопках ToolStrip
            selectedTournamentSystem = "Швейцарская система";
            tsDropSystem.Text = "Система: Швейцарская";
            menuSwiss.Checked = true;
            menuRoundRobin.Checked = false;

            selectedRoundMode = "Жеребьевка 1-го тура";
            tsSplitParings.Text = "Жеребьевка (1-й тур)";
            menuRound1.Checked = true;
            menuRoundNext.Checked = false;

            lstPairings.Items.Clear();
            dgvPlayers.DataSource = null;
            pbStatus.Visible = false;
            lblStatus.Text = "Турнир сброшен. Настройки возвращены к начальным.";
        }

        private void FormOne_Load(object sender, EventArgs e) => LoadSheetsNames();

        private void btnResetTournament_Click(object sender, EventArgs e)
        {
            // Показываем диалоговое окно с кнопками ОК и Отмена (MessageBoxButtons.OKCancel)
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите сбросить все текущие данные и результаты турнира?",
                "Подтверждение сброса",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning);

            // Если пользователь нажал "ОК", выполняем сброс
            if (result == DialogResult.OK)
            {
                ResetTournamentData();
                MessageBox.Show("Все данные турнира успешно сброшены!", "Сброс завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            // Если нажата кнопка "Отмена" (или крестик закрытия окна), блок if пропускается,
            // диалог просто закрывается, а все данные турнира остаются нетронутыми.
        }



        private void btnExportPairings_Click(object sender, EventArgs e)
        {
            // Проверяем, есть ли сформированные пары для выгрузки
            if (currentRoundPairings.Count == 0)
            {
                MessageBox.Show("Сначала проведите жеребьевку, чтобы сформировать пары для экспорта!", "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Используем актуальные переменные класса вместо несуществующих ComboBox
            string systemName = selectedTournamentSystem;

            // Настраиваем системное окно выбора места сохранения файла
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Сохранить результаты жеребьевки";
                // Предлагаем на выбор текстовый документ или таблицу для Excel
                saveDialog.Filter = "Текстовый документ (*.txt)|*.txt|Таблица CSV для Excel (*.csv)|*.csv";
                saveDialog.InitialDirectory = _fileService.GetTournamentsDirectory();
                saveDialog.RestoreDirectory = true;
                // Формируем понятное имя файла по умолчанию
                saveDialog.FileName = $"Жеребьевка_{currentSelectedSheet}_Тур_{currentRound}";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _fileService.ExportPairings(saveDialog.FileName, currentSelectedSheet, selectedTournamentSystem, currentRound, currentRoundPairings);
                        lblStatus.Text = $"Пары успешно экспортированы в файл: {Path.GetFileName(saveDialog.FileName)}";
                        MessageBox.Show("Файл жеребьевки успешно сохранен!", "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void menuSwiss_Click(object sender, EventArgs e)
        {
            selectedTournamentSystem = "Швейцарская система";
            tsDropSystem.Text = "Система: Швейцарская";

            // Переключаем визуальную галочку
            menuSwiss.Checked = true;
            menuRoundRobin.Checked = false;
        }

        private void menuRoundRobin_Click(object sender, EventArgs e)
        {
            selectedTournamentSystem = "Круговая система (Round-robin)";
            tsDropSystem.Text = "Система: Круговая";

            menuSwiss.Checked = false;
            menuRoundRobin.Checked = true;
        }

        private void tsSplitParings_ButtonClick_1(object sender, EventArgs e)
        {
            if (selectedRoundMode == "Жеребьевка 1-го тура")
            {
                // Если выбран 1-й тур — генерируем начальные пары
                btnGeneratePairings_Click(sender, e);
            }
            else
            {
                // Если выбран режим следующих туров — симулируем/фиксируем результаты 
                // и сразу генерируем пары для нового тура
                btnSimulateResults_Click(sender, e);

                // Если симуляция прошла успешно (игроки есть), сразу строим сетку на новый тур
                if (players.Count >= 2) btnGeneratePairings_Click(sender, e);
            }
        }

        private void menuRound1_Click(object sender, EventArgs e)
        {
            selectedRoundMode = "Жеребьевка 1-го тура";
            tsSplitParings.Text = "Жеребьевка (1-й тур)";
            menuRound1.Checked = true;
            menuRoundNext.Checked = false;
        }

        private void menuRoundNext_Click(object sender, EventArgs e)
        {
            selectedRoundMode = "Жеребьевка последующих туров";
            tsSplitParings.Text = "След. тур (Симуляция + Пары)";
            menuRound1.Checked = false;
            menuRoundNext.Checked = true;
        }

        private void menuImportLocal_Click(object sender, EventArgs e) => openToolStripButton_Click(sender, e);

        private void openToolStripButton_Click(object sender, EventArgs e)
        {
            if (lstPairings.Items.Count > 0)
            {
                if (MessageBox.Show("На экране уже отображаются текущие пары. При загрузке файла с диска они будут заменены. Продолжить?",
                "Загрузка файла жеребьевки", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel) return;
            }
            openPairingsDialog.Title = "Выберите файл с парами и досками турнира";
            openPairingsDialog.Filter = "Файлы жеребьевки (.txt;.csv)|.txt;.csv|Текстовые файлы (.txt)|.txt|Таблицы CSV (.csv)|.csv";
            openPairingsDialog.FileName = "";
            openPairingsDialog.InitialDirectory = _fileService.GetTournamentsDirectory();
            openPairingsDialog.RestoreDirectory = true;

            if (openPairingsDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pbStatus.Visible = true;
                    pbStatus.Style = ProgressBarStyle.Blocks;
                    pbStatus.Value = 40;
                    var result = _fileService.ImportPairings(openPairingsDialog.FileName);
                    lstPairings.Items.Clear();
                    foreach (var item in result.Items) lstPairings.Items.Add(item);
                    pbStatus.Value = 100;
                    lblStatus.Text = $"Открыт файл: {Path.GetFileName(openPairingsDialog.FileName)} | Игровых досок: {result.BoardsCount}";
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "Ошибка при чтении файла с диска.";
                    MessageBox.Show($"Не удалось прочитать файл: {ex.Message}", "Ошибка открытия", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    pbStatus.Visible = false;
                }
            }
        }

        private void menuUploadToGoogle_Click(object sender, EventArgs e)
        {
            if (lstPairings.Items.Count == 0)
            {
                MessageBox.Show("На экране нет пар для выгрузки! Проведите жеребьевку или откройте сохраненный файл.", "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                pbStatus.Visible = true;
                pbStatus.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = "Создание нового листа и отправка данных в Google...";
                Application.DoEvents();

                var lines = lstPairings.Items.Cast<object>().Select(i => i.ToString() ?? "").ToList();
                var uploadResult = _sheetsService.UploadPairings(currentSelectedSheet, currentRound, lines);
                LoadSheetsNames();
                lblStatus.Text = $"Успешно выгружено на новый лист: «{uploadResult.SheetTitle}»";
                MessageBox.Show($"Пары и рассадка по доскам ({uploadResult.BoardsCount} досок) записаны в Google Таблицу на лист «{uploadResult.SheetTitle}»!", "Выгрузка завершена", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Ошибка выгрузки в Google Таблицу.";
                MessageBox.Show($"Не удалось записать данные. Убедитесь, что у сервисного аккаунта есть права «Редактор».\nДетали: {ex.Message}", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                pbStatus.Style = ProgressBarStyle.Blocks;
                pbStatus.Value = 100;
                pbStatus.Visible = false;
            }
        }

        // 1. Клик по кнопке со значком принтера на ToolStrip
        private void printToolStripButton_Click(object sender, EventArgs e)
        {
            if (lstPairings.Items.Count == 0)
            {
                MessageBox.Show("На экране нет сформированных пар для печати!", "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Сбрасываем счетчик строк перед началом новой печати
            printLineIndex = 0;
            printParingsDialog.Document = printPairingsDoc;

            // Открываем системное окно выбора принтера
            if (printParingsDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    lblStatus.Text = "Отправка документа на печать...";
                    printPairingsDoc.Print(); // Запускает событие PrintPage
                    lblStatus.Text = "Жеребьевка успешно отправлена на печать.";
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "Ошибка печати.";
                    MessageBox.Show($"Ошибка при печати документа: {ex.Message}", "Ошибка принтера", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void printPairingsDoc_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            if (e.Graphics == null) return;

            // Настраиваем шрифты для заголовка и списка досок
            Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            Font subTitleFont = new Font("Segoe UI", 10, FontStyle.Italic);
            Font bodyFont = new Font("Consolas", 11, FontStyle.Regular); // Моноширинный шрифт для ровных столбцов

            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;
            float yPos = topMargin;

            // Печатаем шапку только на первой странице
            if (printLineIndex == 0)
            {
                e.Graphics.DrawString($"ШАХМАТНЫЙ ТУРНИР: {currentSelectedSheet}", titleFont, Brushes.Black, leftMargin, yPos);
                yPos += 30;
                e.Graphics.DrawString($"Система: {selectedTournamentSystem} | Тур №{currentRound} | Дата: {DateTime.Now:dd.MM.yyyy}", subTitleFont, Brushes.DimGray, leftMargin, yPos);
                yPos += 25;

                // Рисуем разделительную линию
                e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, e.MarginBounds.Right, yPos);
                yPos += 15;
            }

            // Печатаем пары из списка lstPairings построчно
            float lineHeight = bodyFont.GetHeight(e.Graphics) + 8;

            while (printLineIndex < lstPairings.Items.Count)
            {
                // Проверяем, не закончилось ли место на текущем листе А4
                if (yPos + lineHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true; // Сообщаем принтеру, что нужен следующий лист
                    return;
                }

                string lineText = lstPairings.Items[printLineIndex].ToString() ?? "";
                e.Graphics.DrawString(lineText, bodyFont, Brushes.Black, leftMargin, yPos);

                yPos += lineHeight;
                printLineIndex++;
            }

            // Все строки напечатаны, больше страниц не требуется
            e.HasMorePages = false;
            printLineIndex = 0;
        }


       

        private void menuOpenFolder_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем (или автоматически создаем) нашу рабочую папку ChessTournaments
                string folderPath = _fileService.GetTournamentsDirectory();

                // Запускаем Проводник Windows с открытием этой директории
                Process.Start(new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = folderPath,
                    UseShellExecute = true
                });

                lblStatus.Text = $"Открыта папка турниров: {folderPath}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть папку в Проводнике: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void helpToolStripButton_Click(object sender, EventArgs e)
        {
            // 1. Получаем актуальную версию приложения из свойств сборки (.NET 10)
            var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            string versionStr = version != null ? $"{version.Major}.{version.Minor}.{version.Build}" : "1.0.1";

            // 2. Читаем текст инструкции из файла рядом с .exe
            string mdPath = Path.Combine(Application.StartupPath, "Instruction.md");
            string txtPath = Path.Combine(Application.StartupPath, "Instruction.txt");
            string helpText = "Файл инструкции (Instruction.md) не найден в папке с программой.";

            if (File.Exists(mdPath))
            {
                // Читаем Markdown и слегка очищаем символы разметки (# и **) для комфортного чтения в окне
                helpText = File.ReadAllText(mdPath, System.Text.Encoding.UTF8)
                               .Replace("### ", "")
                               .Replace("## ", "")
                               .Replace("# ", "")
                               .Replace("**", "");
            }
            else if (File.Exists(txtPath))
            {
                helpText = File.ReadAllText(txtPath, System.Text.Encoding.UTF8);
            }

            // 3. Создаем и показываем аккуратное всплывающее окно справки
            Form helpForm = new Form
            {
                Text = $"Справка — Astrogon_Labs Chess Pairing (Версия {versionStr})",
                Size = new System.Drawing.Size(750, 550),
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = true,
                ShowIcon = false
            };

            // Верхняя панель с информацией о версии и авторе
            Label lblHeader = new Label
            {
                Text = $"♔ Система шахматной жеребьевки | Версия: {versionStr} | Разработчик: Astrogon_Labs",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.WhiteSmoke,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new System.Windows.Forms.Padding(15, 0, 0, 0)
            };

            // Многострочное текстовое поле с прокруткой для самой инструкции
            RichTextBox rtbContent = new RichTextBox
            {
                Text = helpText,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                Font = new System.Drawing.Font("Segoe UI", 10.5f),
                BackColor = System.Drawing.Color.White,
                Padding = new System.Windows.Forms.Padding(15),
                DetectUrls = true // Делает ссылку на Google Таблицу внутри текста кликабельной!
            };

            // Открытие ссылки на Google Таблицу в браузере при клике прямо из справки
            rtbContent.LinkClicked += (s, args) =>
            {
                if (!string.IsNullOrEmpty(args.LinkText))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = args.LinkText,
                        UseShellExecute = true
                    });
                }
            };

            helpForm.Controls.Add(rtbContent);
            helpForm.Controls.Add(lblHeader);
            helpForm.ShowDialog(this);
        }
    }
}
