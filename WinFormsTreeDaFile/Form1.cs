namespace WinFormsTreeDaFile
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnLeggi_Click(object sender, EventArgs e)
        {
            if (!File.Exists(txtFile.Text))
            {
                MessageBox.Show("Il path inserito non esiste",
                    "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string path = txtFile.Text;
            string[] datiFile = File.ReadAllLines(path);

            treeFile.Nodes.Add(AlberoDaFile(datiFile));
        }

        // C:\Users\DELL\source\repos\EsAlberoDaFile\EsAlberoDaFile\Albero.txt
        public TreeNode AlberoDaFile(string[] datiAlbero)
        {
            TreeNode root = new TreeNode();
            foreach (var dato in datiAlbero)
            {
                string[] infoNodo = dato.Split(" ");
                string stringNodo = infoNodo[0];
                string stringPadre = infoNodo[1];

                if (stringNodo == stringPadre)
                {
                    root.Name = stringNodo;
                }
                else
                {
                    var padre = CercaNodo(root, stringPadre);
                    padre.Nodes.Add(new TreeNode(stringNodo));
                }
            }

            return root;
        }

        public TreeNode CercaNodo(TreeNode nodo, string nome)
        {
            if (nodo.Name == nome)
                return nodo;

            foreach (TreeNode nodoDaCercare in nodo.Nodes)
            {
                var nodoTrovato = CercaNodo(nodoDaCercare, nome);
                if (nodoTrovato != null)
                    return nodoTrovato;
            }
            return null;
        }
    }
}
