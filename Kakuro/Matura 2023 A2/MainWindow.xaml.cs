using Kakuro;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml;

namespace Matura_2023_A2
{
    
    public partial class MainWindow : Window
    {
        public Field field = new Field();

        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void generateField()
        {
            if (field.cells == null)
            {
                return;
            }

            UniGrid.Children.Clear();
            UniGrid.Rows = field.Row;
            UniGrid.Columns = field.Column;

            foreach (var cellRow in field.cells)
            {
                foreach (var item1 in cellRow)
                {
                    switch (item1.Type) 
                    {
                        case CellType.Sum:
                            KakuroControl kaku = new();
                            kaku.Horizontal = item1.Horizontal;
                            kaku.Vertical = item1.Vertical;
                            UniGrid.Children.Add(kaku);
                            item1.Sum = kaku;
                            break;
                        case CellType.Inactiv:
                            TextBlock block = new();
                            block.Background = Brushes.Black;
                            UniGrid.Children.Add(block);
                            item1.Blocked = block;
                            break;
                        default:
                            TextBox box = new();
                            box.BorderBrush = Brushes.Black;
                            box.FontSize = 20;
                            box.TextChanged += TextBox_TextChanged;
                            UniGrid.Children.Add(box);
                            item1.Interactive = box;
                            item1.Type = CellType.Input;
                            break;
                    }
                }
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "xml files (*.xml)|*.xml";
            bool generate = false;
            if (openFileDialog.ShowDialog(this) == true)
            {
                field = new Field();

                using var file = openFileDialog.OpenFile();
                using XmlReader xmlReader = XmlReader.Create(file);
                while (xmlReader.Read())
                {
                    if (xmlReader.NodeType == XmlNodeType.Element)
                    {
                        switch (xmlReader.Name)
                        {
                            case "Kakuro":
                                if (xmlReader.HasAttributes)
                                {
                                    while (xmlReader.MoveToNextAttribute())
                                    {
                                        if(xmlReader.Name == "Rows")
                                        {
                                            field.Row = int.Parse(xmlReader.Value);
                                        }
                                        if (xmlReader.Name == "Columns")
                                        {
                                            field.Column = int.Parse(xmlReader.Value);
                                        }
                                    }

                                    field.cells.Clear();
                                    for (int row = 0; row < field.Row; row++)
                                    {
                                        List<Cell> currentRow = new List<Cell>();
                                        for (int col = 0; col < field.Column; col++)
                                        {
                                            currentRow.Add(new Cell(CellType.Empty));
                                        }
                                        field.cells.Add(currentRow);
                                    }
                                    generate = true;
                                }
                                break;
                            case "Field":
                                int x = 0;
                                int y = 0;
                                while (xmlReader.MoveToNextAttribute())
                                {
                                    if (xmlReader.Name == "X")
                                    {
                                        x = int.Parse(xmlReader.Value);
                                    }
                                    if (xmlReader.Name == "Y")
                                    {
                                        y = int.Parse(xmlReader.Value);
                                    }
                                }
                                field.cells[y][x] = new Cell(CellType.Inactiv);
                                break;
                            case "Sum":
                                int x2 = 0;
                                int y2 = 0;
                                int hori = 0;
                                int verti = 0;
                                while (xmlReader.MoveToNextAttribute())
                                {
                                    if (xmlReader.Name == "X")
                                    {
                                        x2 = int.Parse(xmlReader.Value);
                                    }
                                    if (xmlReader.Name == "Y")
                                    {
                                        y2 = int.Parse(xmlReader.Value);
                                    }
                                    if (xmlReader.Name == "Horizontal")
                                    {
                                        hori = int.Parse(xmlReader.Value);
                                    }
                                    if (xmlReader.Name == "Vertical")
                                    {
                                        verti = int.Parse(xmlReader.Value);
                                    }
                                }
                                field.cells[y2][x2] = new(CellType.Sum, hori, verti);
                                break;
                        }
                    }
                }
                if (generate)
                {
                    generateField();
                } else
                {
                    MessageBox.Show("Falsches XML Format");
                }
                
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox box = (TextBox)sender;
            var oldValue = (string) box.Tag;
            if (!int.TryParse(box.Text, out int result))
            {
                if (box.Text == String.Empty)
                {
                    box.Text = String.Empty;
                    box.Tag = String.Empty;
                } else
                {
                    box.Text = oldValue;
                }
                 
                return;
            }
            
            box.Tag = box.Text;
            Cell celli = getCellByBox(box);
            celli.Value = result;
            checkhoriz(celli);
            checkVertic(celli);
        }

        private void checkhoriz(Cell cell)
        {
            int sum = 0;
            int vertic = 0;
            List<Cell> cells = new List<Cell>();
            List<Evaluate> evalList = new();
            int row = getRow(cell);
            HashSet<int> uniques = new HashSet<int>();
            List<Cell> nonUnique = new();

            foreach (var item in field.cells[row])
            {
                if (item.Type == CellType.Sum)
                {
                    if (vertic != 0)
                    {
                        if (sum != vertic && sum != 0)
                        {
                            Evaluate eval = new Evaluate();
                            eval.Summe = vertic;
                            eval.Cells = cells.Select(item => item).ToList(); 
                            evalList.Add(eval);
                           // makeRed(cells);
                            cells.Clear();
                            sum = 0;
                            vertic = 0;
                            uniques.Clear();
                        }
                        else
                        {
                            resetBoxes(cells);
                            cells.Clear();
                            sum = 0;
                            vertic = 0;
                            uniques.Clear();
                        }
                    }
                    if (item.Horizontal != 0)
                    {
                        vertic = item.Horizontal;
                    }
                }
                if (item.Type == CellType.Input)
                {
                    if (!uniques.Add(item.Value))
                    {
                        nonUnique.Add(item);
                    }
                    sum += item.Value;
                    cells.Add(item);
                }
            }
            if (sum != vertic)
            {
                Evaluate eval = new Evaluate();
                eval.Summe = vertic;
                eval.Cells = cells;
                evalList.Add(eval);
                //makeRed(cells);
            }
            else
            {
                resetBoxes(cells);
            }
            evalList.Add(new Evaluate() { Summe = 0, Cells = nonUnique });
            foreach (var item in evalList)
            {
                makeRed(item.Cells);
            }
        }

        private void checkVertic(Cell cell)
        {
            int sum = 0;
            int vertic = 0;
            List<Cell> cells = new List<Cell>();
            List<Evaluate> evalList = new();
            int coll = getCollumn(cell);
            HashSet<int> uniques = new HashSet<int>();
            List<Cell> nonUnique = new();

            for (int i = 0; i < field.Row; i++)
            {
                //coll ist fixed x
                //i wird dann durchlaufen so
                Cell item = field.cells[i][coll];
                if (item.Type == CellType.Sum)
                {
                    if (vertic != 0)
                    {
                        if (sum != vertic && sum != 0)
                        {
                            Evaluate eval = new Evaluate();
                            eval.Summe = vertic;
                            eval.Cells = cells.Select(item => item).ToList();
                            evalList.Add(eval);
                            // makeRed(cells);
                            uniques.Clear();
                            cells.Clear();
                            sum = 0;
                            vertic = 0;
                        }
                        else
                        {
                            resetBoxes(cells);
                            cells.Clear();
                            sum = 0;
                            vertic = 0;
                            uniques.Clear();
                        }
                    }
                    if (item.Vertical != 0)
                    {
                        vertic = item.Vertical;
                    }
                }
                if (item.Type == CellType.Input)
                {
                    if (!uniques.Add(item.Value))
                    {
                     nonUnique.Add(item);   
                    }
                    sum += item.Value;
                    cells.Add(item);
                }
            }
            if (sum != vertic)
            {
                Evaluate eval = new Evaluate();
                eval.Summe = vertic;
                eval.Cells = cells;
                evalList.Add(eval);
                //makeRed(cells);
            }
            else
            {
                resetBoxes(cells);
            }
            evalList.Add(new Evaluate() { Summe=0, Cells=nonUnique});
            foreach (var item in evalList)
            {
                makeRed(item.Cells);
            }
        }

        private int getRow(Cell cell)
        {
            int counter = 0;
            foreach (var item in field.cells)
            {
                if (item.Contains(cell))
                {
                    return counter;
                }
                counter++;
            }
            return -1;
        }

        private int getCollumn(Cell cell)
        {
            for (int i = 0; i < field.Row; i++)
            {
                for (int j = 0; j < field.Column; j++)
                { 
                    if (field.cells[i][j] == cell)
                    {
                        return j;
                    }
                }
            }
            return -1;
        }

        private Cell? getCellByBox(TextBox box)
        {
            foreach (var rows in field.cells)
            {
                foreach (var item in rows)
                {
                    if(ReferenceEquals(item.Interactive, box))
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        private void makeRed(List<Cell> cells)
        {
            foreach (var cell in cells)
            {
                if (cell.Value != 0)
                {
                    TextBox box = cell.Interactive;
                    box.Background = Brushes.PeachPuff;
                }
            }
        }

        private void resetBoxes(List<Cell> cells)
        {
            foreach (var cell in cells)
            {
                TextBox box = cell.Interactive;
                box.Background = Brushes.Transparent;
            }
        }
    }
}
