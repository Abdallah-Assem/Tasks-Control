using EntityProject.Models;
using System.Windows.Forms.DataVisualization.Charting;

namespace EntityProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        EntityContext context = new EntityContext();
        int selectedTaskID;
        int selectedUserID;
        int selectedUserID2;
        int selectedCategoryID;
        int selectedCategoryID2;
        int pageSize = 5;
        int pageNumber = 1;
        private HashSet<int> alertedTasks = new HashSet<int>();

        private void LoadPage()
        {
            var pageData = context.TaskItems
                .OrderBy(t => t.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Deadline = t.DueDate,
                    Priority = t.Priority,
                    Status = t.Status,
                    UserId = t.User.Id,
                    Username = t.User.Name,
                    CategoryId = t.Category.Id,
                    Category = t.Category.Name
                })
                .ToList();
            homeGrid.DataSource = pageData;
            homeGrid.Columns["Id"].Visible = false;
            homeGrid.Columns["UserId"].Visible = false;
            homeGrid.Columns["CategoryId"].Visible = false;
            var allTasks = context.TaskItems.ToList();
            int totalPages = (int)Math.Ceiling(allTasks.Count / (double)pageSize);
            pagelabel.Text = $"{pageNumber} / {totalPages}";
            prevbtn.Enabled = pageNumber > 1;
            nextbtn.Enabled = pageNumber < totalPages;
        }
        private void RefreshHomeGrid()
        {
            var Tasks = context.TaskItems
                .Select(t => new
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Deadline = t.DueDate,
                    Priority = t.Priority,
                    Status = t.Status,
                    UserId = t.User.Id,
                    Username = t.User.Name,
                    CategoryId = t.Category.Id,
                    Category = t.Category.Name,
                })
                .ToList();
            homeGrid.DataSource = Tasks;
            filterGrid.DataSource = Tasks;
            reportGrid.DataSource = Tasks;
            homeGrid.Columns["Id"].Visible = filterGrid.Columns["Id"].Visible = reportGrid.Columns["Id"].Visible = false;
            homeGrid.Columns["UserId"].Visible = filterGrid.Columns["UserId"].Visible = reportGrid.Columns["UserId"].Visible = false;
            homeGrid.Columns["CategoryId"].Visible = filterGrid.Columns["CategoryId"].Visible = reportGrid.Columns["CategoryId"].Visible = false;
        }
        private void RefreshUserGrid()
        {
            var users = context.Users
                .Select(u => new
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email
                })
                .ToList();
            usersGrid.DataSource = users;
            usersGrid.Columns["Id"].Visible = false;
        }
        private void RefreshCateGrid()
        {
            var cates = context.Categories
                .Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToList();
            cateGrid.DataSource = cates;
            cateGrid.Columns["Id"].Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            overdueTimer.Start();
            // handle readUser, createUser & udUser Combobox
            var userNames = context.Users
                     .Select(u => u.Name)
                     .ToList();
            readUserbox.Items.AddRange(userNames.ToArray());

            var users = context.Users.ToList();
            createUserbox.DataSource = udUserbox.DataSource = users;         // Bind the list
            createUserbox.DisplayMember = udUserbox.DisplayMember = "Name";          // What user sees
            createUserbox.ValueMember = udUserbox.ValueMember = "Id";              // What you get as value
                                                                                   // handle readCategory, createCategory & udCategory Combobox
            var categories = context.Categories
                                   .Select(c => c.Name)
                                   .ToList();

            readCategorybox.Items.AddRange(categories.ToArray());

            var categories2 = context.Categories.ToList();
            createCategorybox.DataSource = udCategorybox.DataSource = categories2;         // Bind the list
            createCategorybox.DisplayMember = udCategorybox.DisplayMember = "Name";          // What user sees
            createCategorybox.ValueMember = udCategorybox.ValueMember = "Id";              // What you get as value

            createStatusbox.SelectedIndex = 0;
            createPrioritybox.SelectedIndex = 0;
            baseTabControl.SelectedTab = homeTab;
            RefreshHomeGrid();
            RefreshUserGrid();
            RefreshCateGrid();
            //handle pages
            pagebox.SelectedIndex = 0;
            pageSize = Convert.ToInt32(pagebox.SelectedItem);
            pageNumber = 1;
            LoadPage();
            foreach (var grid in new[] { homeGrid, filterGrid, reportGrid, usersGrid, cateGrid })
            {
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Color.Gray;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

        }

        private void searchbtn_Click(object sender, EventArgs e)
        {
            var text = searchBar.Text.ToLower();
            var searchedTasks = context.TaskItems
                .Where(t => t.Title.ToLower().StartsWith(text) || t.Description.ToLower().StartsWith(text))
                .Select(s => new
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.DueDate,
                    Priority = s.Priority,
                    Status = s.Status,
                    UserId = s.User.Id,
                    Username = s.User.Name,
                    CategoryId = s.Category.Id,
                    Category = s.Category.Name
                })
                .ToList();
            homeGrid.DataSource = searchedTasks;
            homeGrid.Columns["Id"].Visible = false;
            homeGrid.Columns["UserId"].Visible = false;
            homeGrid.Columns["CategoryId"].Visible = false;
        }

        private void resetbtn_Click(object sender, EventArgs e)
        {
            RefreshHomeGrid();
            searchBar.Clear();
        }
        private void homeGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (homeGrid.CurrentRow != null)
            {
                selectedTaskID = (int)homeGrid.CurrentRow.Cells["Id"].Value;
                selectedUserID = (int)homeGrid.CurrentRow.Cells["UserId"].Value;
                selectedCategoryID = (int)homeGrid.CurrentRow.Cells["CategoryId"].Value;
            }
            if (e.RowIndex >= 0)
            {
                //Read & UD Filling Data
                DataGridViewRow row = homeGrid.Rows[e.RowIndex];
                readTitletxt.Text = udTitletxt.Text = row.Cells[1].Value.ToString();
                readDesctxt.Text = udDesctxt.Text = row.Cells[2].Value.ToString();
                readDatepicker.Value = udDatepicker.Value = (DateTime)row.Cells[3].Value;
                readPrioritybox.SelectedItem = udPrioritybox.SelectedItem = row.Cells[4].Value.ToString();
                readStatusbox.SelectedItem = udStatusbox.SelectedItem = (Status)row.Cells[5].Value;
                readUserbox.SelectedItem = udUserbox.Text = row.Cells[7].Value.ToString();
                readCategorybox.SelectedItem = udCategorybox.Text = row.Cells[9].Value.ToString();
            }
        }
        private void createbtn_Click(object sender, EventArgs e)
        {
            var newTitle = createTitletxt.Text;
            var newDesc = createDesctxt.Text;
            var newDueDate = createDatepicker.Value;
            var newPriority = createPrioritybox.SelectedItem.ToString();
            var newStatus = (Status)createStatusbox.SelectedItem;
            var newUser = (int)createUserbox.SelectedValue;
            var newCategory = (int)createCategorybox.SelectedValue;


            TaskItem t = new TaskItem()
            {
                Title = newTitle,
                Description = newDesc,
                DueDate = newDueDate,
                Priority = newPriority,
                Status = newStatus,
                UserId = newUser,
                CategoryId = newCategory
            };
            if (newStatus == Status.Completed)
            {
                t.CompletedDate = DateTime.UtcNow;
            }
            context.TaskItems.Add(t);
            context.SaveChanges();
            RefreshHomeGrid();
            MessageBox.Show($"New Task Added Successfully.");
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (selectedTaskID == 0)
            {
                MessageBox.Show("Please select a Task to Update");
                return;
            }
            var task = context.TaskItems.FirstOrDefault(t => t.Id == selectedTaskID);
            if (task != null)
            {
                var oldStatus = task.Status;
                task.Title = udTitletxt.Text;
                task.Description = udDesctxt.Text;
                task.DueDate = udDatepicker.Value;
                task.Priority = udPrioritybox.SelectedItem.ToString();
                task.Status = (Status)udStatusbox.SelectedItem;
                task.UserId = (int)udUserbox.SelectedValue;
                task.User = (User)udUserbox.SelectedItem;
                task.CategoryId = (int)udCategorybox.SelectedValue;
                task.Category = (Category)udCategorybox.SelectedItem;
                // calculate complete time
                if (oldStatus != Status.Completed && task.Status == Status.Completed)
                {
                    task.CompletedDate = DateTime.UtcNow;
                }
            }
            context.SaveChanges();
            RefreshHomeGrid();

            MessageBox.Show("Task Updated Successfully.");
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            if (selectedTaskID == 0)
            {
                MessageBox.Show("Please select a Task to delete.");
                return;
            }
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this Task ?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );
            if (confirm == DialogResult.Yes)
            {
                var task = context.TaskItems
                    .FirstOrDefault(t => t.Id == selectedTaskID);
                if (task != null)
                {
                    context.TaskItems.Remove(task);
                    context.SaveChanges();
                    RefreshHomeGrid();
                    MessageBox.Show("Task Deleted Successfully.");
                }
            }
        }

        private void pendingbtn_Click(object sender, EventArgs e)
        {
            var pendingTasks = context.TaskItems
                .Where(t => t.Status == Status.Pending)
                .Select(s => new
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.DueDate,
                    Priority = s.Priority,
                    Status = s.Status,
                    Username = s.User.Name,
                    Category = s.Category.Name
                })
                .ToList();
            filterGrid.DataSource = pendingTasks;
            filterGrid.Columns["Id"].Visible = false;
        }

        private void inprogressbtn_Click(object sender, EventArgs e)
        {
            var inprogressTasks = context.TaskItems
                .Where(t => t.Status == Status.InProgress)
                .Select(s => new
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.DueDate,
                    Priority = s.Priority,
                    Status = s.Status,
                    Username = s.User.Name,
                    Category = s.Category.Name
                })
                .ToList();
            filterGrid.DataSource = inprogressTasks;
            filterGrid.Columns["Id"].Visible = false;
        }

        private void completedbtn_Click(object sender, EventArgs e)
        {
            var completedTasks = context.TaskItems
                .Where(t => t.Status == Status.Completed)
                .Select(s => new
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.DueDate,
                    Priority = s.Priority,
                    Status = s.Status,
                    Username = s.User.Name,
                    Category = s.Category.Name
                })
                .ToList();
            filterGrid.DataSource = completedTasks;
            filterGrid.Columns["Id"].Visible = false;
        }

        private void ascenbtn_Click(object sender, EventArgs e)
        {
            var orderedTasks = context.TaskItems
                .OrderBy(t => t.DueDate)
                .Select(s => new
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.DueDate,
                    Priority = s.Priority,
                    Status = s.Status,
                    Username = s.User.Name,
                    Category = s.Category.Name
                })
                .ToList();
            filterGrid.DataSource = orderedTasks;
            filterGrid.Columns["Id"].Visible = false;
        }

        private void descenbtn_Click(object sender, EventArgs e)
        {
            var orderedTasks = context.TaskItems
                .OrderByDescending(t => t.DueDate)
                .Select(s => new
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.DueDate,
                    Priority = s.Priority,
                    Status = s.Status,
                    Username = s.User.Name,
                    Category = s.Category.Name
                })
                .ToList();
            filterGrid.DataSource = orderedTasks;
            filterGrid.Columns["Id"].Visible = false;
        }

        private void groupPrioritybtn_Click(object sender, EventArgs e)
        {
            var groupedTasks = context.TaskItems
                    .GroupBy(t => t.Priority)
                    .Select(g => new
                    {
                        Priority = g.Key,
                        Count = g.Count(),
                        Tasks = string.Join(", ", g.Select(s => s.Title))
                    })
                    .ToList();
            reportGrid.DataSource = groupedTasks;
        }

        private void lowbtn_Click(object sender, EventArgs e)
        {
            var lowPTasks = context.TaskItems
                .Where(t => t.Priority == "Low")
                .Select(s => new
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.DueDate,
                    Priority = s.Priority,
                    Status = s.Status,
                    Username = s.User.Name,
                    Category = s.Category.Name
                })
                .ToList();
            filterGrid.DataSource = lowPTasks;
            filterGrid.Columns["Id"].Visible = false;
        }

        private void mediumbtn_Click(object sender, EventArgs e)
        {
            var midPTasks = context.TaskItems
                .Where(t => t.Priority == "Medium")
                .Select(s => new
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.DueDate,
                    Priority = s.Priority,
                    Status = s.Status,
                    Username = s.User.Name,
                    Category = s.Category.Name
                })
                .ToList();
            filterGrid.DataSource = midPTasks;
            filterGrid.Columns["Id"].Visible = false;
        }

        private void highbtn_Click(object sender, EventArgs e)
        {
            var highPTasks = context.TaskItems
                .Where(t => t.Priority == "High")
                .Select(s => new
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    Deadline = s.DueDate,
                    Priority = s.Priority,
                    Status = s.Status,
                    Username = s.User.Name,
                    Category = s.Category.Name
                })
                .ToList();
            filterGrid.DataSource = highPTasks;
            filterGrid.Columns["Id"].Visible = false;
        }

        private void pagebox_SelectedIndexChanged(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(pagebox.SelectedItem);
            pageNumber = 1;
            LoadPage();
        }

        private void prevbtn_Click(object sender, EventArgs e)
        {
            if (pageNumber > 1)
            {
                pageNumber--;
                LoadPage();
            }
        }

        private void nextbtn_Click(object sender, EventArgs e)
        {
            int totalTasks = context.TaskItems.Count();
            if ((pageNumber * pageSize) < totalTasks)
            {
                pageNumber++;
                LoadPage();
            }
        }

        private void reportbtn_Click(object sender, EventArgs e)
        {
            var report = context.TaskItems
                .GroupBy(x => x.Status)
                .Select(g => new
                {
                    Status = g.Key.ToString(),
                    Count = g.Count()
                })
                .ToList();
            reportGrid.DataSource = report;
            int completed = context.TaskItems.Count(t => t.Status == Status.Completed);
            int inprogress = context.TaskItems.Count(t => t.Status == Status.InProgress);
            int pending = context.TaskItems.Count(t => t.Status == Status.Pending);

            MessageBox.Show($"Completed: {completed}\nIn Progress: {inprogress}\nPending: {pending}",
                "Task Report",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void overduebtn_Click(object sender, EventArgs e)
        {
            var overdueTasks = context.TaskItems
                .Where(t => t.DueDate < DateTime.Now && t.Status != Status.Completed)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.DueDate,
                    t.Priority,
                    t.Status,
                    Username = t.User.Name
                })
                .ToList();
            reportGrid.DataSource = overdueTasks;
            if (reportGrid.Columns.Contains("Id"))
            {
                reportGrid.Columns["Id"].Visible = true;
            }
            if (overdueTasks.Count == 0)
            {
                MessageBox.Show("No overdue tasks found ✅",
                    "Overdue Tasks",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void overdueTimer_Tick(object sender, EventArgs e)
        {
            var overdueTasks = context.TaskItems
                .Where(t => t.DueDate < DateTime.Now && t.Status != Status.Completed)
                .ToList();
            var newOverdueTasks = overdueTasks
                .Where(t => !alertedTasks.Contains(t.Id))
                .ToList();
            if (newOverdueTasks.Any())
            {
                overdueTimer.Stop();
                string taskList = string.Join("\n", newOverdueTasks.Select(t => $"{t.Title} (Due {t.DueDate:g})"));
                MessageBox.Show($"Overdue tasks: \n\n{taskList}",
                    "Overdue Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                foreach (var task in newOverdueTasks)
                {
                    alertedTasks.Add(task.Id);
                }
                overdueTimer.Start();
            }
        }

        private void avgTimebtn_Click(object sender, EventArgs e)
        {
            var completedTasks = context.TaskItems
                .Where(t => t.CompletedDate != null)
                .ToList();
            if (!completedTasks.Any())
            {
                MessageBox.Show("No completed tasks found.",
                    "Average Completion Time",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }
            var avgMin = completedTasks
                .Average(t => (t.CompletedDate.Value - t.CreatedDate).TotalMinutes);
            TimeSpan avgTime = TimeSpan.FromMinutes(avgMin);
            MessageBox.Show(
                $"Average Completion Time:\n{avgTime.Days} Days\n{avgTime.Hours} Hours\n {avgTime.Minutes} Minutes",
                "Task Report",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
            var showingrid = completedTasks
                .Select(c => new
                {
                    Title = c.Title,
                    Deadline = c.DueDate,
                    Status = c.Status,
                    Started = c.CreatedDate,
                    Finished = c.CompletedDate
                })
                .ToList();
            reportGrid.DataSource = showingrid;
            reportGrid.Columns["Status"].Visible = false;
        }

        private void addUserbtn_Click(object sender, EventArgs e)
        {
            var newName = userNameAddtxt.Text;
            var newEmail = emailAddtxt.Text;

            User u = new User()
            {
                Name = newName,
                Email = newEmail
            };

            context.Users.Add(u);
            context.SaveChanges();
            RefreshUserGrid();
            MessageBox.Show($"User: {u.Name} Added Successfully.");
            Form1_Load(this, EventArgs.Empty);
        }

        private void usersGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (usersGrid.CurrentRow != null)
            {
                selectedUserID2 = (int)usersGrid.CurrentRow.Cells[0].Value;
            }
            if (e.RowIndex >= 0)
            {
                //Read & UD Filling Data
                DataGridViewRow row = usersGrid.Rows[e.RowIndex];
                userUDtxt.Text = row.Cells[1].Value.ToString();
                userEmailUDtxt.Text = row.Cells[2].Value.ToString();
            }
        }

        private void updateUserbtn_Click(object sender, EventArgs e)
        {
            if (selectedUserID2 == 0)
            {
                MessageBox.Show("Please select a User to Update");
                return;
            }
            var user = context.Users.FirstOrDefault(u => u.Id == selectedUserID2);
            if (user != null)
            {
                user.Name = userUDtxt.Text;
                user.Email = userEmailUDtxt.Text;
            }
            context.SaveChanges();
            RefreshUserGrid();

            MessageBox.Show("User Updated Successfully.");
            Form1_Load(this, EventArgs.Empty);
        }

        private void deleteUserbtn_Click(object sender, EventArgs e)
        {
            if (selectedUserID2 == 0)
            {
                MessageBox.Show("Please select User to delete.");
                return;
            }
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this User ?\n(Tasks that's given to user may be affected)",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );
            if (confirm == DialogResult.Yes)
            {
                var user = context.Users
                    .FirstOrDefault(u => u.Id == selectedUserID2);
                if (user != null)
                {
                    context.TaskItems.RemoveRange(user.TaskItems);
                    context.Users.Remove(user);
                    context.SaveChanges();
                    RefreshUserGrid();
                    MessageBox.Show("User Deleted Successfully.");
                }
            }
            Form1_Load(this, EventArgs.Empty);
        }

        private void addCatebtn_Click(object sender, EventArgs e)
        {
            var newCate = addCatetxt.Text;

            Category c = new Category()
            {
                Name = newCate
            };

            context.Categories.Add(c);
            context.SaveChanges();
            RefreshCateGrid();
            MessageBox.Show($"Category: {c.Name} Added Successfully.");
            Form1_Load(this, EventArgs.Empty);
        }

        private void cateGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (cateGrid.CurrentRow != null)
            {
                selectedCategoryID2 = (int)cateGrid.CurrentRow.Cells[0].Value;
            }
            if (e.RowIndex >= 0)
            {
                //Read & UD Filling Data
                DataGridViewRow row = cateGrid.Rows[e.RowIndex];
                udCatetxt.Text = row.Cells[1].Value.ToString();
            }
        }

        private void updateCatebtn_Click(object sender, EventArgs e)
        {
            if (selectedCategoryID2 == 0)
            {
                MessageBox.Show("Please select a Category to Update");
                return;
            }
            var cate = context.Categories.FirstOrDefault(c => c.Id == selectedCategoryID2);
            if (cate != null)
            {
                cate.Name = udCatetxt.Text;
            }
            context.SaveChanges();
            RefreshCateGrid();

            MessageBox.Show("Category Updated Successfully.");
            Form1_Load(this, EventArgs.Empty);
        }

        private void deleteCatebtn_Click(object sender, EventArgs e)
        {
            if (selectedCategoryID2 == 0)
            {
                MessageBox.Show("Please select Category to delete.");
                return;
            }
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this Category ?\n(Tasks belong to this category may be affected)",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );
            if (confirm == DialogResult.Yes)
            {
                var cate = context.Categories
                    .FirstOrDefault(u => u.Id == selectedCategoryID2);
                if (cate != null)
                {
                    context.TaskItems.RemoveRange(cate.taskItems);
                    context.Categories.Remove(cate);
                    context.SaveChanges();
                    RefreshCateGrid();
                    MessageBox.Show("Category Deleted Successfully.");
                }
            }
            Form1_Load(this, EventArgs.Empty);
        }

        private void homeGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (homeGrid.Columns[e.ColumnIndex].Name == "Priority" && e.Value != null)
            {
                string priority = e.Value.ToString();

                if (priority == "High")
                {
                    e.CellStyle.BackColor = Color.DarkRed;
                    e.CellStyle.ForeColor = Color.White;
                }
                else if (priority == "Medium")
                {
                    e.CellStyle.BackColor = Color.Yellow;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (priority == "Low")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
            if (homeGrid.Columns["Deadline"] != null && e.RowIndex >= 0)
            {
                var row2 = homeGrid.Rows[e.RowIndex];
                var status = row2.Cells["Status"].Value?.ToString();
                var deadline = (DateTime)row2.Cells["Deadline"].Value;

                // If not completed AND past deadline → RED background
                if (status != "Completed" && deadline < DateTime.Now)
                {
                    row2.DefaultCellStyle.BackColor = Color.LightCoral;
                    row2.DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }

        private void homeGrid_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = homeGrid.Rows[e.RowIndex];
            if (row.Cells["Status"].Value?.ToString() == "Completed")
            {
                row.DefaultCellStyle.BackColor = Color.LightGray;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
            
        }

        private void filterGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (filterGrid.Columns[e.ColumnIndex].Name == "Priority" && e.Value != null)
            {
                string priority = e.Value.ToString();

                if (priority == "High")
                {
                    e.CellStyle.BackColor = Color.DarkRed;
                    e.CellStyle.ForeColor = Color.White;
                }
                else if (priority == "Medium")
                {
                    e.CellStyle.BackColor = Color.Yellow;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (priority == "Low")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void filterGrid_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = filterGrid.Rows[e.RowIndex];
            if (row.Cells["Status"].Value?.ToString() == "Completed")
            {
                row.DefaultCellStyle.BackColor = Color.LightGray;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void reportGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (reportGrid.Columns[e.ColumnIndex].Name == "Priority" && e.Value != null)
            {
                string priority = e.Value.ToString();

                if (priority == "High")
                {
                    e.CellStyle.BackColor = Color.DarkRed;
                    e.CellStyle.ForeColor = Color.White;
                }
                else if (priority == "Medium")
                {
                    e.CellStyle.BackColor = Color.Yellow;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (priority == "Low")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void reportGrid_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = reportGrid.Rows[e.RowIndex];

            if (reportGrid.Columns.Contains("Status"))
            {
                var statusValue = row.Cells["Status"].Value?.ToString();
                if (statusValue == "Completed")
                {
                    row.DefaultCellStyle.BackColor = Color.LightGray;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }
    }
}
