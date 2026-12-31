struct UndergroundSystem {
    // fields here
}

impl UndergroundSystem {
    fn new() -> Self {
        // code here
        Self {}
    }

    fn check_in(&mut self, id: i32, station_name: String, t: i32) {
        // code here
    }

    fn check_out(&mut self, id: i32, station_name: String, t: i32) {
        // code here
    }

    fn get_average_time(&self, start_station: String, end_station: String) -> f64 {
        // code here
        0.0
    }
}

fn main() {
    let mut system = UndergroundSystem::new();
    system.check_in(45, "Leyton".to_string(), 3);
    system.check_in(32, "Paradise".to_string(), 8);
    system.check_out(45, "Waterloo".to_string(), 15);
    system.check_out(32, "Cambridge".to_string(), 22);
    println!("{}", system.get_average_time("Paradise".to_string(), "Cambridge".to_string()));
    system.check_in(10, "Leyton".to_string(), 24);
    system.check_out(10, "Waterloo".to_string(), 38);
    println!("{}", system.get_average_time("Leyton".to_string(), "Waterloo".to_string()));
}

#[cfg(test)]
mod tests;
