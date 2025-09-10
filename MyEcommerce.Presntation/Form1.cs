using MyEcommerce.Application.Constracts;
using MyEcommerce.Application.Mapper;
using MyEcommerce.Application.Services.CategoryServices;
using MyEcommerce.Context;
using MyEcommerce.DTOs.CategoryDTOs;
using MyEcommerce.Infrastructure;
using MyEcommerce.Models;

namespace MyEcommerce.Presntation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            MapsterConfig.RegisterMapsterconfiguration();
            MyEcommerceContext _context = new MyEcommerceContext();
            ICategoreRepository _categoreRepository = new CategoryRepository(_context);
            _categoryService = new CategoryService(_categoreRepository);// Not a Responsipility on Form to create Service
        }
        ICategoryService _categoryService;
        List<CategoryDTO> _categoryList;
        BindingSource _bindingSource;
        //private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    _categoryList = _categoryService.GetAllCategories();
        //    _bindingSource = new BindingSource(_categoryList, "");
        //    dataGridView1.DataSource = _bindingSource;
        //    dataGridView1.Columns[0].ReadOnly = true;
        //    //Add
        //    _bindingSource.AddingNew += (s, ev) =>
        //    {
        //        // Category category = new Category();
        //        CreateCategoryDTO newCategory = new CreateCategoryDTO();
        //        ev.NewObject = newCategory;
        //        _categoryService.CreateCategory(newCategory);
        //    };
        //    //Delete
        //    dataGridView1.UserDeletingRow += (sender, e) =>
        //    {
        //        if (e.Row.DataBoundItem is Category DeCategory)
        //        {
        //            _categoryService.DeleteCategory(DeCategory);
        //        }
        //    };

        //}

        //private void saveToolStripMenuItem1_Click(object sender, EventArgs e)
        //{
        //    int r = _categoryService.SaveCategory();
        //    MessageBox.Show($" {r} Rows effected");
        //}

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            _categoryList = _categoryService.GetAllCategories();
            _bindingSource = new BindingSource(_categoryList, "");
            dataGridView1.DataSource = _bindingSource;
            dataGridView1.Columns[0].ReadOnly = true;
            //Add
            _bindingSource.AddingNew += (s, ev) =>
            {
                // Category category = new Category();
                CreateCategoryDTO newCategory = new CreateCategoryDTO();
                ev.NewObject = newCategory;
                _categoryService.CreateCategory(newCategory);
            };
            //Delete
            dataGridView1.UserDeletingRow += (sender, e) =>
            {
                if (e.Row.DataBoundItem is Category DeCategory)
                {
                    _categoryService.DeleteCategory(DeCategory);
                }
            };
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int r = _categoryService.SaveCategory();
            MessageBox.Show($" {r} Rows effected");
        }
    }
}
