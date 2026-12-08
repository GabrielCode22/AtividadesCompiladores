public class Programa {
    public static void main(String[] args) {
        int a = 10;
        int b = 20;
        int resultado = (a + b);
        String mensagem = "Resultado:";
        boolean ativo = true;
        double media = (((a + b) + 1) / 2.0);
        resultado = ((resultado * 2) - 30);
        System.out.println(mensagem);
        System.out.println(resultado);
        System.out.println(media);
        if ((ativo && ((resultado >= 30) || (!(ativo))))) {
            System.out.println("Programa finalizado");
        } else {
            System.out.println("Programa interrompido");
        }
    }
}
